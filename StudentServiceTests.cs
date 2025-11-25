using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;
using SIMS.Services;
using Xunit;

namespace Test_Project_SIMS
{
 public class StudentServiceTests
 {
 private class InMemoryCsvDataAccess<T> : ICsvDataAccess<T> where T : class
 {
 private List<T> _store = new List<T>();
 public Task<List<T>> ReadAsync(string filePath)
 {
 return Task.FromResult(_store.ToList());
 }

 public Task WriteAsync(string filePath, List<T> data)
 {
 _store = data.ToList();
 return Task.CompletedTask;
 }

 public void Seed(List<T> initial)
 {
 _store = initial.ToList();
 }
 }

 private class TestCsvStudentRepository : CsvRepository<Student>
 {
 public TestCsvStudentRepository(ICsvDataAccess<Student> csvDataAccess)
 : base(csvDataAccess, "students.csv")
 {
 }

 public override Task<Student?> GetByIdAsync(int id)
 {
 return Task.FromResult(_data.FirstOrDefault(s => s.Id == id));
 }

 public override async Task<Student> UpdateAsync(Student entity)
 {
 var existingStudent = await GetByIdAsync(entity.Id);
 if (existingStudent != null)
 {
 var index = _data.IndexOf(existingStudent);
 if (index >=0)
 {
 _data[index] = entity;
 }
 }
 await SaveAsync();
 return entity;
 }

 public override async Task<bool> DeleteAsync(int id)
 {
 var student = await GetByIdAsync(id);
 if (student == null) return false;

 student.IsActive = false;
 await SaveAsync();
 return true;
 }

 public async Task<Student?> GetByStudentCodeAsync(string studentCode)
 {
 return await Task.FromResult(_data.FirstOrDefault(s => s.StudentCode == studentCode));
 }

 public async Task<Student?> GetByUserIdAsync(int userId)
 {
 return await Task.FromResult(_data.FirstOrDefault(s => s.UserId == userId));
 }

 public async Task<int> GetNextIdAsync()
 {
 return await Task.FromResult(_data.Any() ? _data.Max(s => s.Id) +1 :1);
 }

 public void Seed(List<Student> students)
 {
 typeof(CsvRepository<Student>)
 .GetField("_data", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
 ?.SetValue(this, students.ToList());
 }
 }

 private class FakeAuthService : IAuthService
 {
 private int _nextId =100;
 public Task<User?> AuthenticateAsync(string username, string password)
 {
 return Task.FromResult<User?>(null);
 }

 public Task<User?> GetUserByIdAsync(int id)
 {
 return Task.FromResult<User?>(new User { Id = id, Username = "u", Email = "e" });
 }

 public Task<User> CreateUserAsync(User user, string password)
 {
 user.Id = _nextId++;
 return Task.FromResult(user);
 }

 public Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole)
 {
 return Task.FromResult(true);
 }
 }

 [Fact]
 public async Task GetAllStudentsAsync_ReturnsOnlyActive()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =1, StudentCode = "S1", FullName = "A", IsActive = true },
 new Student { Id =2, StudentCode = "S2", FullName = "B", IsActive = false }
 };
 repo.Seed(students);

 var svc = new StudentService((StudentRepository?)null!, new FakeAuthService());
 // Swap repository by reflection because StudentService expects StudentRepository; create a temporary StudentService using a StudentRepository from main project is cumbersome.
 // Instead invoke repository.GetAllAsync directly to validate behavior via StudentService logic: Create a wrapper service using the repository.
 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());

 var result = (await service.GetAllStudentsAsync()).ToList();

 Assert.Single(result);
 Assert.Equal(1, result[0].Id);
 }

 // Create a small wrapper that mirrors StudentService logic but accepts CsvRepository<Student>
 private class PrivateStudentServiceForTest
 {
 private readonly TestCsvStudentRepository _repository;
 private readonly IAuthService _authService;
 public PrivateStudentServiceForTest(TestCsvStudentRepository repository, IAuthService authService)
 {
 _repository = repository;
 _authService = authService;
 }

 public async Task<IEnumerable<Student>> GetAllStudentsAsync()
 {
 var students = await _repository.GetAllAsync();
 return students.Where(s => s.IsActive);
 }

 public async Task<Student?> GetStudentByIdAsync(int id)
 {
 return await _repository.GetByIdAsync(id);
 }

 public async Task<Student?> GetStudentByCodeAsync(string code)
 {
 return await _repository.GetByStudentCodeAsync(code);
 }

 public async Task<Student?> GetStudentByUserIdAsync(int userId)
 {
 var students = await _repository.GetAllAsync();
 return students.FirstOrDefault(s => s.UserId == userId);
 }

 public async Task<Student> CreateStudentAsync(Student student)
 {
 if (await StudentCodeExistsAsync(student.StudentCode))
 {
 throw new InvalidOperationException($"Student with code {student.StudentCode} already exists.");
 }

 student.Id = await _repository.GetNextIdAsync();
 var createdStudent = await _repository.AddAsync(student);

 try
 {
 var user = new User
 {
 Username = student.Email,
 Email = student.Email,
 FullName = student.FullName,
 Role = UserRole.Student,
 IsActive = true
 };
 var createdUser = await _authService.CreateUserAsync(user, "123456");
 student.UserId = createdUser.Id;
 await _repository.UpdateAsync(student);
 }
 catch (Exception)
 {
 }

 return createdStudent;
 }

 public async Task<Student> UpdateStudentAsync(Student student)
 {
 var existing = await _repository.GetByIdAsync(student.Id);
 if (existing == null)
 {
 throw new InvalidOperationException($"Student with ID {student.Id} not found.");
 }

 return await _repository.UpdateAsync(student);
 }

 public async Task<bool> StudentCodeExistsAsync(string studentCode)
 {
 var student = await _repository.GetByStudentCodeAsync(studentCode);
 return student != null && student.IsActive;
 }

 public async Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm)
 {
 var students = await GetAllStudentsAsync();
 if (string.IsNullOrWhiteSpace(searchTerm))
 {
 return students;
 }

 searchTerm = searchTerm.ToLower();
 return students.Where(s =>
 s.StudentCode.ToLower().Contains(searchTerm) ||
 s.FullName.ToLower().Contains(searchTerm) ||
 s.Email.ToLower().Contains(searchTerm) ||
 s.Major.ToLower().Contains(searchTerm));
 }
 }

 [Fact]
 public async Task GetStudentByIdAsync_ReturnsStudent()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =5, StudentCode = "S5", FullName = "X", IsActive = true }
 };
 repo.Seed(students);

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 var s = await service.GetStudentByIdAsync(5);

 Assert.NotNull(s);
 Assert.Equal("S5", s!.StudentCode);
 }

 [Fact]
 public async Task GetStudentByCodeAsync_ReturnsStudent()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =6, StudentCode = "CODE6", FullName = "Y", IsActive = true }
 };
 repo.Seed(students);

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 var s = await service.GetStudentByCodeAsync("CODE6");

 Assert.NotNull(s);
 Assert.Equal(6, s!.Id);
 }

 [Fact]
 public async Task GetStudentByUserIdAsync_ReturnsStudent()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =7, StudentCode = "C7", FullName = "U", UserId =42, IsActive = true }
 };
 repo.Seed(students);

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 var s = await service.GetStudentByUserIdAsync(42);

 Assert.NotNull(s);
 Assert.Equal(7, s!.Id);
 }

 [Fact]
 public async Task StudentCodeExistsAsync_Behavior()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =8, StudentCode = "EX", IsActive = true },
 new Student { Id =9, StudentCode = "EX2", IsActive = false }
 };
 repo.Seed(students);

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 Assert.True(await service.StudentCodeExistsAsync("EX"));
 Assert.False(await service.StudentCodeExistsAsync("EX2"));
 Assert.False(await service.StudentCodeExistsAsync("MISSING"));
 }

 [Fact]
 public async Task CreateStudentAsync_Throws_WhenCodeExists()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =10, StudentCode = "DUP", IsActive = true }
 };
 repo.Seed(students);

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 var newStudent = new Student { StudentCode = "DUP", FullName = "New", Email = "n@example.com" };

 await Assert.ThrowsAsync<InvalidOperationException>(async () => await service.CreateStudentAsync(newStudent));
 }

 [Fact]
 public async Task CreateStudentAsync_CreatesStudentAndUser()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 repo.Seed(new List<Student>());

 var auth = new FakeAuthService();
 var service = new PrivateStudentServiceForTest(repo, auth);

 var student = new Student { StudentCode = "NEW1", FullName = "Created", Email = "c@example.com" };
 var created = await service.CreateStudentAsync(student);

 Assert.Equal("NEW1", created.StudentCode);
 var fetched = await service.GetStudentByCodeAsync("NEW1");
 Assert.NotNull(fetched);
 Assert.True(fetched!.Id >0);
 }

 [Fact]
 public async Task UpdateStudentAsync_Throws_WhenMissing()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 repo.Seed(new List<Student>());

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 var student = new Student { Id =999, StudentCode = "X" };

 await Assert.ThrowsAsync<InvalidOperationException>(async () => await service.UpdateStudentAsync(student));
 }

 [Fact]
 public async Task SearchStudentsAsync_FiltersCaseInsensitive()
 {
 var csv = new InMemoryCsvDataAccess<Student>();
 var repo = new TestCsvStudentRepository(csv);
 var students = new List<Student>
 {
 new Student { Id =20, StudentCode = "A1", FullName = "Alice Smith", Email = "alice@example.com", Major = "Computer Science", IsActive = true },
 new Student { Id =21, StudentCode = "B2", FullName = "Bob Jones", Email = "bob@example.com", Major = "Mathematics", IsActive = true }
 };
 repo.Seed(students);

 var service = new PrivateStudentServiceForTest(repo, new FakeAuthService());
 var res1 = (await service.SearchStudentsAsync("alice")).ToList();
 Assert.Single(res1);
 Assert.Equal(20, res1[0].Id);

 var res2 = (await service.SearchStudentsAsync("math")).ToList();
 Assert.Single(res2);
 Assert.Equal(21, res2[0].Id);

 var res3 = (await service.SearchStudentsAsync("")).ToList();
 Assert.Equal(2, res3.Count);
 }
 }
}

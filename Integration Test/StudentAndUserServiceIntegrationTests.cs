using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;
using SIMS.Services;
using SIMS.Interfaces;
using Xunit;

namespace Integration_Test
{
 public class StudentAndUserServiceIntegrationTests
 {
 private TRepo CreateRepoWithData<TRepo, TItem>(List<TItem> data)
 where TRepo : CsvRepository<TItem>
 where TItem : class
 {
 var repo = (TRepo)Activator.CreateInstance(typeof(TRepo), new object[] { new DummyCsvAccess<TItem>(), new ConfigurationBuilder().Build() })!;
 var field = typeof(CsvRepository<TItem>).GetField("_data", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy)!;
 field.SetValue(repo, data);
 return repo;
 }

 private class DummyCsvAccess<T> : ICsvDataAccess<T> where T : class
 {
 public Task<List<T>> ReadAsync(string filePath) => Task.FromResult(new List<T>());
 public Task WriteAsync(string filePath, List<T> data) => Task.CompletedTask;
 }

 private class DummyAuthService : IAuthService
 {
 public bool ThrowOnCreate { get; set; }
 public List<(User, string)> Created = new List<(User, string)>();

 public Task<User?> AuthenticateAsync(string username, string password) => Task.FromResult<User?>(null);
 public Task<User?> GetUserByIdAsync(int id) => Task.FromResult<User?>(null);
 public Task<User> CreateUserAsync(User user, string password)
 {
 if (ThrowOnCreate) throw new Exception("create failed");
 Created.Add((user, password));
 user.Id =42; // arbitrary
 return Task.FromResult(user);
 }
 public Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole) => Task.FromResult(false);
 }

 [Fact]
 public async Task StudentService_GettersSearch_CreateUpdateDelete_Works()
 {
 var students = new List<Student>
 {
 new Student { Id =1, StudentCode = "S001", FullName = "Alice", Email = "a@x.com", Major = "CS", IsActive = true },
 new Student { Id =2, StudentCode = "S002", FullName = "Bob", Email = "b@x.com", Major = "EE", IsActive = false }
 };

 var studentRepo = CreateRepoWithData<StudentRepository, Student>(students);
 var auth = new DummyAuthService();
 var svc = new StudentService(studentRepo, auth);

 var all = (await svc.GetAllStudentsAsync()).ToList();
 Assert.Single(all); // only active
 Assert.Equal("Alice", all[0].FullName);

 var byId = await svc.GetStudentByIdAsync(1);
 Assert.NotNull(byId);

 var byCode = await svc.GetStudentByCodeAsync("S001");
 Assert.NotNull(byCode);
 Assert.Equal("Alice", byCode!.FullName);

 var byUserId = await svc.GetStudentByUserIdAsync(0);
 Assert.Null(byUserId);

 // Search
 var search = (await svc.SearchStudentsAsync("alice")).ToList();
 Assert.Single(search);

 // Create student: auth will create user and set UserId on student
 var newStudent = new Student { StudentCode = "S003", FullName = "Charlie", Email = "c@x.com", Major = "CS" };
 var created = await svc.CreateStudentAsync(newStudent);
 Assert.Equal(3, created.Id);
 // Student repository updated _data, ensure it's present
 var allAfter = (await studentRepo.GetAllAsync()).ToList();
 Assert.Equal(3, allAfter.Count);
 // Because auth succeeded, student's UserId is set and repo.UpdateAsync was called; check created object's UserId
 Assert.Equal(42, newStudent.UserId);

 // When auth fails, student still created
 var auth2 = new DummyAuthService { ThrowOnCreate = true };
 var studentRepo2 = CreateRepoWithData<StudentRepository, Student>(new List<Student>());
 var svc2 = new StudentService(studentRepo2, auth2);
 var s2 = new Student { StudentCode = "S010", FullName = "FailUser", Email = "f@x.com", Major = "ME" };
 var created2 = await svc2.CreateStudentAsync(s2);
 Assert.Equal(1, created2.Id);

 // Update student - existing
 created.FullName = "Charlie Updated";
 var updated = await svc.UpdateStudentAsync(created);
 Assert.Equal("Charlie Updated", updated.FullName);

 // Update student - not found throws
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await svc.UpdateStudentAsync(new Student { Id =999, FullName = "X" }));

 // Delete
 var delOk = await svc.DeleteStudentAsync(created.Id);
 Assert.True(delOk);
 var afterDel = await studentRepo.GetByIdAsync(created.Id);
 Assert.Null(afterDel);

 // StudentCodeExists
 Assert.True(await svc.StudentCodeExistsAsync("S001"));
 Assert.False(await svc.StudentCodeExistsAsync("NOPE"));
 }

 [Fact]
 public async Task UserService_CRUD_AndChecks_Works()
 {
 var users = new List<User>
 {
 new User { Id =1, Username = "u1", Email = "u1@x.com", IsActive = true },
 new User { Id =2, Username = "u2", Email = "u2@x.com", IsActive = false }
 };

 var userRepo = CreateRepoWithData<UserRepository, User>(users);
 var svc = new UserService(userRepo);

 var active = (await svc.GetAllUsersAsync()).ToList();
 Assert.Single(active);
 var all = (await svc.GetAllUsersAsync(includeInactive: true)).ToList();
 Assert.Equal(2, all.Count);

 var byId = await svc.GetByIdAsync(1);
 Assert.NotNull(byId);
 Assert.Equal("u1", byId!.Username);

 var byUsername = await svc.GetByUsernameAsync("u1");
 Assert.NotNull(byUsername);

 var byEmail = await svc.GetByEmailAsync("u1@x.com");
 Assert.NotNull(byEmail);

 // Create
 var newUser = new User { Username = "u3", Email = "u3@x.com", FullName = "New" };
 var createdOk = await svc.CreateAsync(newUser);
 Assert.True(createdOk);
 var allAfterCreate = (await svc.GetAllUsersAsync(includeInactive: true)).ToList();
 Assert.Equal(3, allAfterCreate.Count);

 // Update
 newUser.FullName = "Updated";
 var updOk = await svc.UpdateAsync(newUser);
 Assert.True(updOk);

 // Soft delete
 var softOk = await svc.SoftDeleteAsync(newUser.Id);
 Assert.True(softOk);
 var fetched = await svc.GetByIdAsync(newUser.Id);
 Assert.False(fetched!.IsActive);

 // Restore
 var restoreOk = await svc.RestoreAsync(newUser.Id);
 Assert.True(restoreOk);
 var fetched2 = await svc.GetByIdAsync(newUser.Id);
 Assert.True(fetched2!.IsActive);

 // UsernameExists / EmailExists
 Assert.True(await svc.UsernameExistsAsync("u1"));
 Assert.False(await svc.UsernameExistsAsync("nope"));
 Assert.True(await svc.EmailExistsAsync("u1@x.com"));
 Assert.False(await svc.EmailExistsAsync("nope@x.com"));
 }
 }
}

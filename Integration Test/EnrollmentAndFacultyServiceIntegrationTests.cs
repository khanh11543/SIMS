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
using Xunit;

namespace Integration_Test
{
 public class EnrollmentAndFacultyServiceIntegrationTests
 {
 private TRepo CreateRepoWithData<TRepo, TItem>(List<TItem> data)
 where TRepo : CsvRepository<TItem>
 where TItem : class
 {
 var repo = (TRepo)Activator.CreateInstance(typeof(TRepo), new object[] { new DummyCsvAccess<TItem>(), new ConfigurationBuilder().Build() })!;
 var field = typeof(CsvRepository<TItem>).GetField("_data", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy);
 field!.SetValue(repo, data);
 return repo;
 }

 private class DummyCsvAccess<T> : SIMS.Interfaces.ICsvDataAccess<T> where T : class
 {
 public Task<List<T>> ReadAsync(string filePath) => Task.FromResult(new List<T>());
 public Task WriteAsync(string filePath, List<T> data) => Task.CompletedTask;
 }

 [Fact]
 public async Task CreateEnrollment_SucceedsAndIncrementsClassCount()
 {
 var enrollments = new List<Enrollment>();
 var courses = new List<Course> { new Course { Id =1, CourseCode = "C1", CourseName = "Course1", IsActive = true } };
 var classes = new List<Class> { new Class { Id =1, ClassName = "CL1", CourseId =1, MaxStudents =2, CurrentStudents =0, IsActive = true } };

 var enrollmentRepo = CreateRepoWithData<EnrollmentRepository, Enrollment>(enrollments);
 var courseRepo = CreateRepoWithData<CourseRepository, Course>(courses);
 var classRepo = CreateRepoWithData<ClassRepository, Class>(classes);

 var svc = new EnrollmentService(enrollmentRepo, courseRepo, classRepo);

 var e = new Enrollment { StudentId =10, CourseId =1, ClassId =1, Semester = "Fall", Year =2025 };
 var created = await svc.CreateEnrollmentAsync(e);

 Assert.Equal(1, created.Id);
 Assert.Equal(EnrollmentStatus.Active, created.Status);
 Assert.True((DateTime.Now - created.EnrollmentDate).TotalSeconds <5);

 var c = await classRepo.GetByIdAsync(1);
 Assert.Equal(1, c!.CurrentStudents);
 }

 [Fact]
 public async Task CreateEnrollment_Throws_WhenStudentAlreadyEnrolled()
 {
 var enrollments = new List<Enrollment> { new Enrollment { Id =1, StudentId =10, CourseId =1, ClassId =1, Status = EnrollmentStatus.Active } };
 var courses = new List<Course> { new Course { Id =1, CourseCode = "C1", CourseName = "Course1", IsActive = true } };
 var classes = new List<Class> { new Class { Id =1, ClassName = "CL1", CourseId =1, MaxStudents =10, CurrentStudents =1, IsActive = true } };

 var enrollmentRepo = CreateRepoWithData<EnrollmentRepository, Enrollment>(enrollments);
 var courseRepo = CreateRepoWithData<CourseRepository, Course>(courses);
 var classRepo = CreateRepoWithData<ClassRepository, Class>(classes);

 var svc = new EnrollmentService(enrollmentRepo, courseRepo, classRepo);

 var e = new Enrollment { StudentId =10, CourseId =1, ClassId =1 };
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await svc.CreateEnrollmentAsync(e));
 }

 [Fact]
 public async Task CreateEnrollment_Throws_WhenCourseNotFound()
 {
 var enrollments = new List<Enrollment>();
 var courses = new List<Course>();
 var classes = new List<Class> { new Class { Id =1, ClassName = "CL1", CourseId =1, MaxStudents =10, CurrentStudents =0, IsActive = true } };

 var enrollmentRepo = CreateRepoWithData<EnrollmentRepository, Enrollment>(enrollments);
 var courseRepo = CreateRepoWithData<CourseRepository, Course>(courses);
 var classRepo = CreateRepoWithData<ClassRepository, Class>(classes);

 var svc = new EnrollmentService(enrollmentRepo, courseRepo, classRepo);

 var e = new Enrollment { StudentId =11, CourseId =99, ClassId =1 };
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await svc.CreateEnrollmentAsync(e));
 }

 [Fact]
 public async Task CreateEnrollment_Throws_WhenClassFullOrInactive()
 {
 var enrollments = new List<Enrollment>();
 var courses = new List<Course> { new Course { Id =1, CourseCode = "C1", CourseName = "Course1", IsActive = true } };
 var classesFull = new List<Class> { new Class { Id =1, ClassName = "CL1", CourseId =1, MaxStudents =1, CurrentStudents =1, IsActive = true } };
 var classesInactive = new List<Class> { new Class { Id =2, ClassName = "CL2", CourseId =1, MaxStudents =10, CurrentStudents =0, IsActive = false } };

 var enrollmentRepo1 = CreateRepoWithData<EnrollmentRepository, Enrollment>(new List<Enrollment>());
 var courseRepo1 = CreateRepoWithData<CourseRepository, Course>(courses);
 var classRepoFull = CreateRepoWithData<ClassRepository, Class>(classesFull);
 var svcFull = new EnrollmentService(enrollmentRepo1, courseRepo1, classRepoFull);

 var e = new Enrollment { StudentId =20, CourseId =1, ClassId =1 };
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await svcFull.CreateEnrollmentAsync(e));

 var classRepoInactive = CreateRepoWithData<ClassRepository, Class>(classesInactive);
 var svcInactive = new EnrollmentService(enrollmentRepo1, courseRepo1, classRepoInactive);
 var e2 = new Enrollment { StudentId =21, CourseId =1, ClassId =2 };
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await svcInactive.CreateEnrollmentAsync(e2));
 }

 [Fact]
 public async Task DeleteEnrollment_DecrementsClassCountAndRemovesEnrollment()
 {
 var enrollments = new List<Enrollment> { new Enrollment { Id =1, StudentId =10, CourseId =1, ClassId =1 } };
 var classes = new List<Class> { new Class { Id =1, ClassName = "CL1", CourseId =1, MaxStudents =10, CurrentStudents =1, IsActive = true } };

 var enrollmentRepo = CreateRepoWithData<EnrollmentRepository, Enrollment>(enrollments);
 var courseRepo = CreateRepoWithData<CourseRepository, Course>(new List<Course> { new Course { Id =1 } });
 var classRepo = CreateRepoWithData<ClassRepository, Class>(classes);

 var svc = new EnrollmentService(enrollmentRepo, courseRepo, classRepo);

 var ok = await svc.DeleteEnrollmentAsync(1);
 Assert.True(ok);

 var c = await classRepo.GetByIdAsync(1);
 Assert.Equal(0, c!.CurrentStudents);

 var all = (await enrollmentRepo.GetAllAsync()).ToList();
 Assert.Empty(all);
 }

 [Fact]
 public async Task IsStudentEnrolled_Works()
 {
 var enrollments = new List<Enrollment>
 {
 new Enrollment { Id =1, StudentId =50, CourseId =2, Status = EnrollmentStatus.Active },
 new Enrollment { Id =2, StudentId =50, CourseId =3, Status = EnrollmentStatus.Completed }
 };

 var enrollmentRepo = CreateRepoWithData<EnrollmentRepository, Enrollment>(enrollments);
 var svc = new EnrollmentService(enrollmentRepo, CreateRepoWithData<CourseRepository, Course>(new List<Course>()), CreateRepoWithData<ClassRepository, Class>(new List<Class>()));

 Assert.True(await svc.IsStudentEnrolledAsync(50,2));
 Assert.False(await svc.IsStudentEnrolledAsync(50,3));
 Assert.False(await svc.IsStudentEnrolledAsync(99,2));
 }

 [Fact]
 public async Task UpdateEnrollment_Throws_WhenNotFound()
 {
 var enrollments = new List<Enrollment>();
 var enrollmentRepo = CreateRepoWithData<EnrollmentRepository, Enrollment>(enrollments);
 var svc = new EnrollmentService(enrollmentRepo, CreateRepoWithData<CourseRepository, Course>(new List<Course>()), CreateRepoWithData<ClassRepository, Class>(new List<Class>()));

 var e = new Enrollment { Id =99, StudentId =1 };
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await svc.UpdateEnrollmentAsync(e));
 }

 // FacultyService tests
 private class DummyAuthService : SIMS.Interfaces.IAuthService
 {
 public List<(User, string)> CreatedUsers = new List<(User, string)>();
 public bool ThrowOnCreate { get; set; } = false;

 public Task<User?> AuthenticateAsync(string username, string password) => Task.FromResult<User?>(null);
 public Task<User?> GetUserByIdAsync(int id) => Task.FromResult<User?>(null);
 public Task<User> CreateUserAsync(User user, string password)
 {
 if (ThrowOnCreate) throw new Exception("create failed");
 CreatedUsers.Add((user, password));
 user.Id =1;
 return Task.FromResult(user);
 }
 public Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole) => Task.FromResult(false);
 }

 [Fact]
 public async Task FacultyService_Create_CreatesFacultyAndUserWhenEmailProvided()
 {
 var faculties = new List<Faculty>();
 var repo = CreateRepoWithData<FacultyRepository, Faculty>(faculties);
 var auth = new DummyAuthService();
 var svc = new FacultyService(repo, auth);

 var f = new Faculty { FacultyCode = "F1", FacultyName = "Fac1", Email = "admin@fac.com", Dean = "Dean" };
 var ok = await svc.CreateAsync(f);
 Assert.True(ok);
 Assert.Equal(1, f.Id);
 Assert.Single(auth.CreatedUsers);
 var createdUser = auth.CreatedUsers[0].Item1;
 Assert.Equal(f.Email, createdUser.Username);
 Assert.Equal(UserRole.FacultyAdmin, createdUser.Role);
 }

 [Fact]
 public async Task FacultyService_Create_StillCreatesFaculty_WhenUserCreationFails()
 {
 var faculties = new List<Faculty>();
 var repo = CreateRepoWithData<FacultyRepository, Faculty>(faculties);
 var auth = new DummyAuthService { ThrowOnCreate = true };
 var svc = new FacultyService(repo, auth);

 var f = new Faculty { FacultyCode = "F2", FacultyName = "Fac2", Email = "bad@fac.com", Dean = "Dean" };
 var ok = await svc.CreateAsync(f);
 Assert.True(ok);
 Assert.Equal(1, f.Id);
 Assert.Empty(auth.CreatedUsers);
 }

 [Fact]
 public async Task FacultyService_UpdateAndDelete_Works()
 {
 var faculties = new List<Faculty> { new Faculty { Id =1, FacultyCode = "F3", FacultyName = "Fac3" } };
 var repo = CreateRepoWithData<FacultyRepository, Faculty>(faculties);
 var auth = new DummyAuthService();
 var svc = new FacultyService(repo, auth);

 var f = faculties[0];
 f.FacultyName = "Updated";
 var upd = await svc.UpdateAsync(f);
 Assert.True(upd);

 var del = await svc.DeleteAsync(1);
 Assert.True(del);

 var all = (await repo.GetAllAsync()).ToList();
 Assert.Empty(all);
 }
 }
}

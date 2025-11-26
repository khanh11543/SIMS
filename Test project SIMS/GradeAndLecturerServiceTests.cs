using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;
using SIMS.Services;
using SIMS.Interfaces;
using Xunit;

namespace Test_project_SIMS
{
 public class GradeAndLecturerServiceTests
 {
 private TRepo CreateRepoWithData<TRepo, TItem>(List<TItem> data)
 where TRepo : CsvRepository<TItem>
 where TItem : class
 {
 var repo = (TRepo)Activator.CreateInstance(typeof(TRepo), new object[] { new DummyCsvAccess<TItem>(), new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build() })!;
 var field = typeof(CsvRepository<TItem>).GetField("_data", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy)!;
 field.SetValue(repo, data);
 return repo;
 }

 private class DummyCsvAccess<T> : SIMS.Interfaces.ICsvDataAccess<T> where T : class
 {
 public Task<List<T>> ReadAsync(string filePath) => Task.FromResult(new List<T>());
 public Task WriteAsync(string filePath, List<T> data) => Task.CompletedTask;
 }

 // In-memory repository for Grade (IRepository<Grade>)
 private class InMemoryGradeRepository : IRepository<Grade>
 {
 public List<Grade> Data = new List<Grade>();
 public Task<Grade> AddAsync(Grade entity)
 {
 Data.Add(entity);
 return Task.FromResult(entity);
 }

 public Task<bool> DeleteAsync(int id)
 {
 var item = Data.FirstOrDefault(d => d.Id == id);
 if (item == null) return Task.FromResult(false);
 Data.Remove(item);
 return Task.FromResult(true);
 }

 public Task<IEnumerable<Grade>> GetAllAsync() => Task.FromResult<IEnumerable<Grade>>(Data);

 public Task<Grade?> GetByIdAsync(int id) => Task.FromResult(Data.FirstOrDefault(d => d.Id == id));

 public Task<Grade> UpdateAsync(Grade entity)
 {
 var existing = Data.FirstOrDefault(d => d.Id == entity.Id);
 if (existing != null)
 {
 var idx = Data.IndexOf(existing);
 Data[idx] = entity;
 }
 return Task.FromResult(entity);
 }

 public Task SaveAsync() => Task.CompletedTask;
 }

 private class DummyAttendanceService : IAttendanceService
 {
 private readonly List<Attendance> _data;
 public DummyAttendanceService(List<Attendance> data) => _data = data;

 public Task<Attendance> CreateAsync(Attendance attendance) => throw new NotImplementedException();
 public Task<bool> DeleteAsync(int id) => throw new NotImplementedException();
 public Task<IEnumerable<Attendance>> GetAllAsync() => Task.FromResult<IEnumerable<Attendance>>(_data);
 public Task<Attendance?> GetByIdAsync(int id) => Task.FromResult(_data.FirstOrDefault(a => a.Id == id));
 public Task<IEnumerable<Attendance>> GetByClassAndDateAsync(int classId, DateTime date) => Task.FromResult(_data.Where(a => a.ClassId == classId && a.Date.Date == date.Date));
 public Task<IEnumerable<Attendance>> GetByClassAndStudentAsync(int classId, int studentId) => Task.FromResult(_data.Where(a => a.ClassId == classId && a.StudentId == studentId));
 public Task<IEnumerable<Attendance>> GetByClassIdAsync(int classId) => Task.FromResult(_data.Where(a => a.ClassId == classId));
 public Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId) => Task.FromResult(_data.Where(a => a.StudentId == studentId));
 public Task<Attendance> UpdateAsync(Attendance attendance) => throw new NotImplementedException();
 public Task<bool> BulkCreateOrUpdateAsync(List<Attendance> attendances) => throw new NotImplementedException();
 public Task<Dictionary<int, Dictionary<DateTime, Attendance>>> GetAttendanceReportAsync(int classId) => throw new NotImplementedException();
 }

 private class DummyEnrollmentService : IEnrollmentService
 {
 private readonly List<Enrollment> _data;
 public DummyEnrollmentService(List<Enrollment> data) => _data = data;

 public Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment) => throw new NotImplementedException();
 public Task<bool> DeleteEnrollmentAsync(int id) => throw new NotImplementedException();
 public Task<IEnumerable<Enrollment>> GetAllEnrollmentsAsync() => Task.FromResult<IEnumerable<Enrollment>>(_data);
 public Task<Enrollment?> GetEnrollmentByIdAsync(int id) => Task.FromResult(_data.FirstOrDefault(e => e.Id == id));
 public Task<IEnumerable<Enrollment>> GetEnrollmentsByClassIdAsync(int classId) => Task.FromResult<IEnumerable<Enrollment>>(_data.Where(e => e.ClassId == classId));
 public Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId) => Task.FromResult<IEnumerable<Enrollment>>(_data.Where(e => e.CourseId == courseId));
 public Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentIdAsync(int studentId) => Task.FromResult<IEnumerable<Enrollment>>(_data.Where(e => e.StudentId == studentId));
 public Task<Enrollment> UpdateEnrollmentAsync(Enrollment enrollment) => throw new NotImplementedException();
 public Task<bool> IsStudentEnrolledAsync(int studentId, int courseId) => Task.FromResult(_data.Any(e => e.StudentId == studentId && e.CourseId == courseId && e.Status == EnrollmentStatus.Active));
 }

 [Fact]
 public async Task GradeService_CreateUpdateAndCreateOrUpdate_Works()
 {
 var repo = new InMemoryGradeRepository();
 var attendances = new List<Attendance>();
 var enrollments = new List<Enrollment>();
 var attendanceSvc = new DummyAttendanceService(attendances);
 var enrollmentSvc = new DummyEnrollmentService(enrollments);

 var svc = new GradeService(repo, attendanceSvc, enrollmentSvc);

 var g = new Grade { EnrollmentId =1, ClassId =1, StudentId =10, AttendanceScore =5.0 };
 var created = await svc.CreateAsync(g);
 Assert.Equal(1, created.Id);
 Assert.NotNull(created.UpdatedAt);

 created.AttendanceScore =7.0;
 var updated = await svc.UpdateAsync(created);
 Assert.Equal(7.0, updated.AttendanceScore);
 Assert.NotNull(updated.UpdatedAt);

 // CreateOrUpdate: when enrollment exists -> update
 var existing = new Grade { EnrollmentId =2, ClassId =1, StudentId =11, AttendanceScore =4.0 };
 existing.Id =2;
 repo.Data.Add(existing);

 var toUpsert = new Grade { EnrollmentId =2, ClassId =1, StudentId =11, AttendanceScore =9.0 };
 var upserted = await svc.CreateOrUpdateAsync(toUpsert);
 Assert.Equal(2, upserted.Id);
 Assert.Equal(9.0, upserted.AttendanceScore);

 // CreateOrUpdate: new enrollment -> create
 var newGrade = new Grade { EnrollmentId =3, ClassId =1, StudentId =12, AttendanceScore =8.0 };
 var created2 = await svc.CreateOrUpdateAsync(newGrade);
 Assert.Equal(3, created2.Id);
 }

 [Fact]
 public async Task CalculateAttendanceScore_NoAttendances_ReturnsFullScore()
 {
 var repo = new InMemoryGradeRepository();
 var attendances = new List<Attendance>();
 var enrollments = new List<Enrollment> { new Enrollment { Id =1, ClassId =1, StudentId =10 } };
 var attendanceSvc = new DummyAttendanceService(attendances);
 var enrollmentSvc = new DummyEnrollmentService(enrollments);
 var svc = new GradeService(repo, attendanceSvc, enrollmentSvc);

 var score = await svc.CalculateAttendanceScoreAsync(1);
 Assert.Equal(10, score);
 }

 [Fact]
 public async Task CalculateAttendanceScore_ComputesCorrectly()
 {
 var repo = new InMemoryGradeRepository();
 //4 sessions:3 present,1 late => points =3 +0.5 =3.5 => percentage =87.5 => score =8
 var attendances = new List<Attendance>
 {
 new Attendance { Id =1, ClassId =1, StudentId =10, Date = DateTime.Today, Status = AttendanceStatus.Present },
 new Attendance { Id =2, ClassId =1, StudentId =10, Date = DateTime.Today.AddDays(-1), Status = AttendanceStatus.Present },
 new Attendance { Id =3, ClassId =1, StudentId =10, Date = DateTime.Today.AddDays(-2), Status = AttendanceStatus.Present },
 new Attendance { Id =4, ClassId =1, StudentId =10, Date = DateTime.Today.AddDays(-3), Status = AttendanceStatus.Late }
 };
 var enrollments = new List<Enrollment> { new Enrollment { Id =1, ClassId =1, StudentId =10 } };
 var attendanceSvc = new DummyAttendanceService(attendances);
 var enrollmentSvc = new DummyEnrollmentService(enrollments);
 var svc = new GradeService(repo, attendanceSvc, enrollmentSvc);

 var score = await svc.CalculateAttendanceScoreAsync(1);
 Assert.Equal(8, score);
 }

 // LecturerService tests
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
 user.Id =99;
 return Task.FromResult(user);
 }
 public Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole) => Task.FromResult(false);
 }

 [Fact]
 public async Task LecturerService_Create_SetsUserIdWhenAuthSucceeds()
 {
 var lecturers = new List<Lecturer>();
 var repo = CreateRepoWithData<LecturerRepository, Lecturer>(lecturers);
 var auth = new DummyAuthService();
 var svc = new LecturerService(repo, auth);

 var lec = new Lecturer { LecturerCode = "L1", FullName = "Lect1", Email = "lec1@x.com", FacultyId =1 };
 var ok = await svc.CreateAsync(lec);
 Assert.True(ok);
 Assert.Equal(1, lec.Id);
 Assert.Equal(99, lec.UserId);
 Assert.Single(auth.CreatedUsers);
 }

 [Fact]
 public async Task LecturerService_Create_StillCreates_WhenAuthFails()
 {
 var lecturers = new List<Lecturer>();
 var repo = CreateRepoWithData<LecturerRepository, Lecturer>(lecturers);
 var auth = new DummyAuthService { ThrowOnCreate = true };
 var svc = new LecturerService(repo, auth);

 var lec = new Lecturer { LecturerCode = "L2", FullName = "Lect2", Email = "lec2@x.com", FacultyId =1 };
 var ok = await svc.CreateAsync(lec);
 Assert.True(ok);
 Assert.Equal(1, lec.Id);
 Assert.Equal(0, lec.UserId); // not set because CreateUserAsync threw
 }

 [Fact]
 public async Task LecturerService_GettersAndUpdateDelete_Works()
 {
 var lecturers = new List<Lecturer>
 {
 new Lecturer { Id =1, LecturerCode = "LC1", FullName = "A", Email = "a@x.com", UserId =5, FacultyId =2 },
 new Lecturer { Id =2, LecturerCode = "LC2", FullName = "B", Email = "b@x.com", UserId =6, FacultyId =2 }
 };
 var repo = CreateRepoWithData<LecturerRepository, Lecturer>(lecturers);
 var auth = new DummyAuthService();
 var svc = new LecturerService(repo, auth);

 var all = (await svc.GetAllAsync()).ToList();
 Assert.Equal(2, all.Count);

 var byUser = await svc.GetByUserIdAsync(5);
 Assert.Equal("A", byUser!.FullName);

 var byEmail = await svc.GetByEmailAsync("b@x.com");
 Assert.Equal(2, byEmail!.Id);

 var byCode = await svc.GetByCodeAsync("LC1");
 Assert.Equal(1, byCode!.Id);

 var byFaculty = (await svc.GetByFacultyAsync(2)).ToList();
 Assert.Equal(2, byFaculty.Count);

 // update
 var lec = byCode;
 lec!.FullName = "A Updated";
 var upd = await svc.UpdateAsync(lec);
 Assert.True(upd);

 // delete
 var del = await svc.DeleteAsync(1);
 Assert.True(del);

 var remaining = (await repo.GetAllAsync()).ToList();
 Assert.Single(remaining);
 Assert.Equal(2, remaining[0].Id);
 }
 }
}

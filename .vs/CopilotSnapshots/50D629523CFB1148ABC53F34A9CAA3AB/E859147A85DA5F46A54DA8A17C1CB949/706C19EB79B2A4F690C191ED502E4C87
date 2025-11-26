using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Services;
using Xunit;

namespace Integration_Test
{
 public class AttendanceServiceIntegrationTests
 {
 private class InMemoryAttendanceRepository : IRepository<Attendance>
 {
 private readonly List<Attendance> _data;

 public InMemoryAttendanceRepository(IEnumerable<Attendance>? seed = null)
 {
 _data = seed?.Select(a => Clone(a)).ToList() ?? new List<Attendance>();
 }

 public Task<IEnumerable<Attendance>> GetAllAsync() => Task.FromResult(_data.AsEnumerable());

 public Task<Attendance?> GetByIdAsync(int id) => Task.FromResult(_data.FirstOrDefault(a => a.Id == id));

 public Task<Attendance> AddAsync(Attendance entity)
 {
 // mimic repository behavior by adding a clone to the list and returning it
 var toAdd = Clone(entity);
 _data.Add(toAdd);
 return Task.FromResult(toAdd);
 }

 public Task<Attendance> UpdateAsync(Attendance entity)
 {
 var existing = _data.FirstOrDefault(a => a.Id == entity.Id);
 if (existing != null)
 {
 var idx = _data.IndexOf(existing);
 _data[idx] = Clone(entity);
 }
 return Task.FromResult(entity);
 }

 public Task<bool> DeleteAsync(int id)
 {
 var existing = _data.FirstOrDefault(a => a.Id == id);
 if (existing != null)
 {
 _data.Remove(existing);
 return Task.FromResult(true);
 }
 return Task.FromResult(false);
 }

 public Task SaveAsync() => Task.CompletedTask;

 private static Attendance Clone(Attendance a) => new Attendance
 {
 Id = a.Id,
 ClassId = a.ClassId,
 StudentId = a.StudentId,
 Date = a.Date,
 ScheduleId = a.ScheduleId,
 Status = a.Status,
 Notes = a.Notes,
 CreatedAt = a.CreatedAt,
 UpdatedAt = a.UpdatedAt,
 CreatedBy = a.CreatedBy
 };
 }

 private static Attendance Sample(int id, int classId, int studentId, DateTime date, int scheduleId =1, AttendanceStatus status = AttendanceStatus.Present, string? notes = null, int createdBy =1)
 => new Attendance
 {
 Id = id,
 ClassId = classId,
 StudentId = studentId,
 Date = date,
 ScheduleId = scheduleId,
 Status = status,
 Notes = notes,
 CreatedAt = DateTime.Now,
 CreatedBy = createdBy
 };

 [Fact]
 public async Task GetAll_GetById_GetByFilters_ReturnExpectedResults()
 {
 var date1 = new DateTime(2025,1,10);
 var date2 = new DateTime(2025,1,11);

 var seed = new[]
 {
 Sample(1,100,10, date1, scheduleId:1, status: AttendanceStatus.Present),
 Sample(2,100,11, date1, scheduleId:1, status: AttendanceStatus.Absent),
 Sample(3,101,10, date2, scheduleId:2, status: AttendanceStatus.Late),
 };

 var repo = new InMemoryAttendanceRepository(seed);
 var svc = new AttendanceService(repo);

 var all = (await svc.GetAllAsync()).ToList();
 Assert.Equal(3, all.Count);

 var byId = await svc.GetByIdAsync(2);
 Assert.NotNull(byId);
 Assert.Equal(11, byId!.StudentId);

 var byClass100 = (await svc.GetByClassIdAsync(100)).ToList();
 Assert.Equal(2, byClass100.Count);
 Assert.All(byClass100, a => Assert.Equal(100, a.ClassId));
 // order by Date descending in service
 Assert.True(byClass100[0].Date >= byClass100[1].Date);

 var byStudent10 = (await svc.GetByStudentIdAsync(10)).ToList();
 Assert.Equal(2, byStudent10.Count);
 Assert.All(byStudent10, a => Assert.Equal(10, a.StudentId));

 var byClassAndDate = (await svc.GetByClassAndDateAsync(100, date1)).ToList();
 Assert.Equal(2, byClassAndDate.Count);
 Assert.All(byClassAndDate, a => Assert.Equal(date1.Date, a.Date.Date));

 var byClassAndStudent = (await svc.GetByClassAndStudentAsync(100,10)).ToList();
 Assert.Single(byClassAndStudent);
 Assert.Equal(10, byClassAndStudent[0].StudentId);
 }

 [Fact]
 public async Task Create_Update_Delete_Workflow_Works()
 {
 var repo = new InMemoryAttendanceRepository();
 var svc = new AttendanceService(repo);

 var newAttendance = new Attendance
 {
 ClassId =200,
 StudentId =20,
 Date = new DateTime(2025,2,1),
 ScheduleId =1,
 Status = AttendanceStatus.Present,
 CreatedBy =5
 };

 var created = await svc.CreateAsync(newAttendance);
 Assert.True(created.Id >0);
 Assert.Equal(200, created.ClassId);
 Assert.True(created.CreatedAt > DateTime.MinValue);

 // Update
 created.Status = AttendanceStatus.Late;
 var updated = await svc.UpdateAsync(created);
 Assert.Equal(AttendanceStatus.Late, updated.Status);
 Assert.True(updated.UpdatedAt.HasValue);

 // Delete
 var deleted = await svc.DeleteAsync(created.Id);
 Assert.True(deleted);
 var shouldBeNull = await svc.GetByIdAsync(created.Id);
 Assert.Null(shouldBeNull);
 }

 [Fact]
 public async Task GetAttendanceReport_Returns_Dictionary_ByStudentAndDate()
 {
 var date1 = new DateTime(2025,3,3);
 var date2 = new DateTime(2025,3,4);

 var seed = new[]
 {
 Sample(1,300,30, date1),
 Sample(2,300,30, date2),
 Sample(3,300,31, date1),
 };

 var repo = new InMemoryAttendanceRepository(seed);
 var svc = new AttendanceService(repo);

 var report = await svc.GetAttendanceReportAsync(300);
 Assert.True(report.ContainsKey(30));
 Assert.True(report.ContainsKey(31));
 Assert.Equal(2, report[30].Count);
 Assert.Single(report[31]);
 Assert.Equal(seed[0].Status, report[30][date1.Date].Status);
 }

 [Fact]
 public async Task BulkCreateOrUpdate_CreatesNewAndUpdatesExisting()
 {
 var date = new DateTime(2025,4,5);

 // existing attendance for student40
 var existing = Sample(10,400,40, date, scheduleId:2, status: AttendanceStatus.Absent);
 var repo = new InMemoryAttendanceRepository(new[] { existing });
 var svc = new AttendanceService(repo);

 // prepare attendances: one updating existing (same student, class, date, schedule), one new
 var updateAttendance = new Attendance
 {
 ClassId =400,
 StudentId =40,
 Date = date,
 ScheduleId =2,
 Status = AttendanceStatus.Present,
 CreatedBy =7
 };

 var newAttendance = new Attendance
 {
 ClassId =400,
 StudentId =41,
 Date = date,
 ScheduleId =2,
 Status = AttendanceStatus.Present,
 CreatedBy =7
 };

 var result = await svc.BulkCreateOrUpdateAsync(new List<Attendance> { updateAttendance, newAttendance });
 Assert.True(result);

 // verify existing was updated (keeps same Id)
 var all = (await svc.GetAllAsync()).ToList();
 var updated = all.FirstOrDefault(a => a.StudentId ==40 && a.ClassId ==400 && a.Date.Date == date.Date && a.ScheduleId ==2);
 Assert.NotNull(updated);
 Assert.Equal(10, updated!.Id); // preserved id
 Assert.Equal(AttendanceStatus.Present, updated.Status);

 // verify new was created
 var created = all.FirstOrDefault(a => a.StudentId ==41);
 Assert.NotNull(created);
 Assert.True(created!.Id !=0);
 Assert.Equal(41, created.StudentId);
 }
 }
}

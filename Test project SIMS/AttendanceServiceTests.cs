using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Models;
using SIMS.Repositories;
using SIMS.Services;
using SIMS.Interfaces;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;

namespace Test_project_SIMS
{
 public class AttendanceServiceTests
 {
 private class InMemoryRepository<T> : IRepository<T> where T : class
 {
 public List<T> Data = new List<T>();

 public Task<T> AddAsync(T entity)
 {
 Data.Add(entity);
 return Task.FromResult(entity);
 }

 public Task<bool> DeleteAsync(int id)
 {
 var prop = typeof(T).GetProperty("Id");
 var item = Data.FirstOrDefault(d => (int)(prop!.GetValue(d) ??0) == id);
 if (item == null) return Task.FromResult(false);
 Data.Remove(item);
 return Task.FromResult(true);
 }

 public Task<IEnumerable<T>> GetAllAsync()
 {
 return Task.FromResult<IEnumerable<T>>(Data);
 }

 public Task<T?> GetByIdAsync(int id)
 {
 var prop = typeof(T).GetProperty("Id");
 var item = Data.FirstOrDefault(d => (int)(prop!.GetValue(d) ??0) == id);
 return Task.FromResult(item);
 }

 public Task<T> UpdateAsync(T entity)
 {
 var prop = typeof(T).GetProperty("Id");
 var id = (int)(prop!.GetValue(entity) ??0);
 var existing = Data.FirstOrDefault(d => (int)(prop!.GetValue(d) ??0) == id);
 if (existing != null)
 {
 var index = Data.IndexOf(existing);
 Data[index] = entity;
 }
 return Task.FromResult(entity);
 }

 public Task SaveAsync() => Task.CompletedTask;
 }

 [Fact]
 public async Task CreateUpdateDeleteAndReport_Workflow_Works()
 {
 var repo = new InMemoryRepository<Attendance>();
 var service = new AttendanceService(repo);

 // Create attendance
 var a1 = new Attendance { ClassId =1, StudentId =10, Date = new DateTime(2025,1,1), ScheduleId =1, Status = AttendanceStatus.Present, CreatedBy =5 };
 var created = await service.CreateAsync(a1);
 Assert.Equal(1, created.Id);
 Assert.Equal(5, created.CreatedBy);

 // Create another
 var a2 = new Attendance { ClassId =1, StudentId =11, Date = new DateTime(2025,1,1), ScheduleId =1, Status = AttendanceStatus.Absent, CreatedBy =5 };
 var created2 = await service.CreateAsync(a2);
 Assert.Equal(2, created2.Id);

 // Get by class
 var classAttendances = (await service.GetByClassIdAsync(1)).ToList();
 Assert.Equal(2, classAttendances.Count);

 // Get by student
 var sAtt = (await service.GetByStudentIdAsync(10)).ToList();
 Assert.Single(sAtt);

 // Update
 created.Status = AttendanceStatus.Late;
 var updated = await service.UpdateAsync(created);
 Assert.Equal(AttendanceStatus.Late, updated.Status);
 Assert.NotNull(updated.UpdatedAt);

 // Report
 var report = await service.GetAttendanceReportAsync(1);
 Assert.True(report.ContainsKey(10));
 Assert.True(report.ContainsKey(11));
 Assert.Equal(AttendanceStatus.Late, report[10][new DateTime(2025,1,1)].Status);

 // Bulk create or update: update existing a2 and add new a3
 var bulkList = new List<Attendance>
 {
 new Attendance { ClassId =1, StudentId =11, Date = new DateTime(2025,1,1), ScheduleId =1, Status = AttendanceStatus.Present, CreatedBy =5 },
 new Attendance { ClassId =1, StudentId =12, Date = new DateTime(2025,1,2), ScheduleId =1, Status = AttendanceStatus.Present, CreatedBy =5 }
 };

 var bulkResult = await service.BulkCreateOrUpdateAsync(bulkList);
 Assert.True(bulkResult);

 var all = (await service.GetAllAsync()).ToList();
 Assert.Equal(3, all.Count);

 // Delete
 var del = await service.DeleteAsync(1);
 Assert.True(del);
 var afterDelete = (await service.GetAllAsync()).ToList();
 Assert.Equal(2, afterDelete.Count);
 }
 }
}

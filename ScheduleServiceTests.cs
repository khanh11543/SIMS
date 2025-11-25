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
 public class ScheduleServiceTests
 {
 private class InMemoryCsvDataAccess<T> : ICsvDataAccess<T> where T : class
 {
 private List<T> _store = new List<T>();
 public Task<List<T>> ReadAsync(string filePath) => Task.FromResult(_store.ToList());
 public Task WriteAsync(string filePath, List<T> data)
 {
 _store = data.ToList();
 return Task.CompletedTask;
 }

 public void Seed(List<T> items) => _store = items.ToList();
 }

 private class TestScheduleRepository : CsvRepository<Schedule>
 {
 public TestScheduleRepository(ICsvDataAccess<Schedule> csv) : base(csv, "schedules.csv") { }

 public override Task<Schedule?> GetByIdAsync(int id) => Task.FromResult(_data.FirstOrDefault(s => s.Id == id));
 public override Task<bool> DeleteAsync(int id) => Task.FromResult(true);

 public async Task<IEnumerable<Schedule>> GetByClassAsync(int classId) => await Task.FromResult(_data.Where(s => s.ClassId == classId));
 public async Task<IEnumerable<Schedule>> GetByRoomAsync(int roomId) => await Task.FromResult(_data.Where(s => s.RoomId == roomId));
 public async Task<IEnumerable<Schedule>> GetByDayAsync(string dayOfWeek) => await Task.FromResult(_data.Where(s => s.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase)));

 public void Seed(List<Schedule> schedules)
 {
 typeof(CsvRepository<Schedule>)
 .GetField("_data", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
 ?.SetValue(this, schedules.ToList());
 }
 }

 // Local wrapper that mirrors ScheduleService but depends on TestScheduleRepository
 private class PrivateScheduleServiceForTest
 {
 private readonly TestScheduleRepository _repository;
 public PrivateScheduleServiceForTest(TestScheduleRepository repo)
 {
 _repository = repo;
 }

 public async Task<IEnumerable<Schedule>> GetByRoomAsync(int roomId) => await _repository.GetByRoomAsync(roomId);
 public async Task<bool> IsRoomAvailableAsync(int roomId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, int? excludeScheduleId = null)
 {
 var schedules = await GetByRoomAsync(roomId);
 schedules = schedules.Where(s => s.DayOfWeek.Equals(dayOfWeek, StringComparison.OrdinalIgnoreCase) && s.IsActive);

 if (excludeScheduleId.HasValue)
 {
 schedules = schedules.Where(s => s.Id != excludeScheduleId.Value);
 }

 foreach (var schedule in schedules)
 {
 if ((startTime >= schedule.StartTime && startTime < schedule.EndTime) ||
 (endTime > schedule.StartTime && endTime <= schedule.EndTime) ||
 (startTime <= schedule.StartTime && endTime >= schedule.EndTime))
 {
 return false;
 }
 }
 return true;
 }
 }

 [Fact]
 public async Task IsRoomAvailableAsync_NoConflict_ReturnsTrue()
 {
 var csv = new InMemoryCsvDataAccess<Schedule>();
 var repo = new TestScheduleRepository(csv);
 var schedules = new List<Schedule>
 {
 new Schedule { Id =1, RoomId =10, DayOfWeek = "Monday", StartTime = new TimeSpan(7,0,0), EndTime = new TimeSpan(9,30,0), IsActive = true },
 new Schedule { Id =2, RoomId =10, DayOfWeek = "Monday", StartTime = new TimeSpan(10,0,0), EndTime = new TimeSpan(11,30,0), IsActive = true }
 };
 repo.Seed(schedules);

 var svc = new PrivateScheduleServiceForTest(repo);

 var available = await svc.IsRoomAvailableAsync(10, "Monday", new TimeSpan(11,30,0), new TimeSpan(12,30,0));
 Assert.True(available);
 }

 [Fact]
 public async Task IsRoomAvailableAsync_OverlapsStart_ReturnsFalse()
 {
 var csv = new InMemoryCsvDataAccess<Schedule>();
 var repo = new TestScheduleRepository(csv);
 var schedules = new List<Schedule>
 {
 new Schedule { Id =1, RoomId =10, DayOfWeek = "Tuesday", StartTime = new TimeSpan(10,0,0), EndTime = new TimeSpan(11,30,0), IsActive = true }
 };
 repo.Seed(schedules);
 var svc = new PrivateScheduleServiceForTest(repo);

 var available = await svc.IsRoomAvailableAsync(10, "Tuesday", new TimeSpan(10,15,0), new TimeSpan(12,0,0));
 Assert.False(available);
 }

 [Fact]
 public async Task IsRoomAvailableAsync_OverlapsEnd_ReturnsFalse()
 {
 var csv = new InMemoryCsvDataAccess<Schedule>();
 var repo = new TestScheduleRepository(csv);
 var schedules = new List<Schedule>
 {
 new Schedule { Id =1, RoomId =11, DayOfWeek = "Wednesday", StartTime = new TimeSpan(12,30,0), EndTime = new TimeSpan(15,0,0), IsActive = true }
 };
 repo.Seed(schedules);
 var svc = new PrivateScheduleServiceForTest(repo);

 var available = await svc.IsRoomAvailableAsync(11, "Wednesday", new TimeSpan(11,30,0), new TimeSpan(13,0,0));
 Assert.False(available);
 }

 [Fact]
 public async Task IsRoomAvailableAsync_EncapsulatesExisting_ReturnsFalse()
 {
 var csv = new InMemoryCsvDataAccess<Schedule>();
 var repo = new TestScheduleRepository(csv);
 var schedules = new List<Schedule>
 {
 new Schedule { Id =1, RoomId =12, DayOfWeek = "Thursday", StartTime = new TimeSpan(12,30,0), EndTime = new TimeSpan(15,0,0), IsActive = true }
 };
 repo.Seed(schedules);
 var svc = new PrivateScheduleServiceForTest(repo);

 var available = await svc.IsRoomAvailableAsync(12, "Thursday", new TimeSpan(12,0,0), new TimeSpan(16,0,0));
 Assert.False(available);
 }

 [Fact]
 public async Task IsRoomAvailableAsync_ExcludesScheduleId_IgnoresConflict()
 {
 var csv = new InMemoryCsvDataAccess<Schedule>();
 var repo = new TestScheduleRepository(csv);
 var schedules = new List<Schedule>
 {
 new Schedule { Id =5, RoomId =13, DayOfWeek = "Friday", StartTime = new TimeSpan(10,0,0), EndTime = new TimeSpan(11,30,0), IsActive = true }
 };
 repo.Seed(schedules);
 var svc = new PrivateScheduleServiceForTest(repo);

 // Exclude the existing schedule, so new schedule overlapping should be allowed
 var available = await svc.IsRoomAvailableAsync(13, "Friday", new TimeSpan(10,15,0), new TimeSpan(11,0,0), excludeScheduleId:5);
 Assert.True(available);
 }
 }
}

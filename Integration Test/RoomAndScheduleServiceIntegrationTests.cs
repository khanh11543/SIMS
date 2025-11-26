using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SIMS.Models;
using SIMS.Repositories;
using SIMS.Services;
using SIMS.Interfaces;
using Xunit;

namespace Integration_Test
{
 public class RoomAndScheduleServiceIntegrationTests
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

 [Fact]
 public async Task RoomService_GettersFilters_CreateUpdateDelete_Works()
 {
 var seed = new List<Room>
 {
 new Room { Id =1, RoomCode = "R101", RoomName = "Room A", Building = "B1", Capacity =30, IsActive = true },
 new Room { Id =2, RoomCode = "R102", RoomName = "Room B", Building = "B1", Capacity =20, IsActive = true },
 new Room { Id =3, RoomCode = "R201", RoomName = "Room C", Building = "B2", Capacity =50, IsActive = false }
 };

 var repo = CreateRepoWithData<RoomRepository, Room>(seed);
 var svc = new RoomService(repo);

 var all = (await svc.GetAllAsync()).ToList();
 Assert.Equal(3, all.Count);

 var byId = await svc.GetByIdAsync(1);
 Assert.NotNull(byId);
 Assert.Equal("R101", byId!.RoomCode);

 var byCode = await svc.GetByCodeAsync("R102");
 Assert.NotNull(byCode);
 Assert.Equal(2, byCode!.Id);

 var byBuilding = (await svc.GetByBuildingAsync("B1")).ToList();
 Assert.Equal(2, byBuilding.Count);
 Assert.All(byBuilding, r => Assert.Equal("B1", r.Building));

 // Create
 var newRoom = new Room { RoomCode = "R300", RoomName = "New Room", Building = "B3", Capacity =40 };
 var createdOk = await svc.CreateAsync(newRoom);
 Assert.True(createdOk);

 var allAfterCreate = (await svc.GetAllAsync()).ToList();
 Assert.Equal(4, allAfterCreate.Count);
 var created = allAfterCreate.FirstOrDefault(r => r.RoomCode == "R300");
 Assert.NotNull(created);
 Assert.Equal(4, created!.Id);

 // Update
 created.RoomName = "Updated Room";
 var updOk = await svc.UpdateAsync(created);
 Assert.True(updOk);
 var fetched = await svc.GetByIdAsync(created.Id);
 Assert.Equal("Updated Room", fetched!.RoomName);

 // Delete
 var delOk = await svc.DeleteAsync(created.Id);
 Assert.True(delOk);
 var afterDel = await svc.GetByIdAsync(created.Id);
 Assert.Null(afterDel);
 }

 [Fact]
 public async Task ScheduleService_Getters_IsRoomAvailable_CreateUpdateDelete_Works()
 {
 // existing schedules for room1 on Monday
 var schedules = new List<Schedule>
 {
 new Schedule { Id =1, ClassId =10, RoomId =1, DayOfWeek = "Monday", StartTime = new TimeSpan(9,0,0), EndTime = new TimeSpan(10,30,0), IsActive = true },
 new Schedule { Id =2, ClassId =11, RoomId =1, DayOfWeek = "Monday", StartTime = new TimeSpan(11,0,0), EndTime = new TimeSpan(12,0,0), IsActive = true },
 // different room
 new Schedule { Id =3, ClassId =12, RoomId =2, DayOfWeek = "Monday", StartTime = new TimeSpan(9,0,0), EndTime = new TimeSpan(10,0,0), IsActive = true }
 };

 var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
 var svc = new ScheduleService(repo);

 var all = (await svc.GetAllAsync()).ToList();
 Assert.Equal(3, all.Count);

 var byId = await svc.GetByIdAsync(1);
 Assert.NotNull(byId);
 Assert.Equal(10, byId!.ClassId);

 var byClass = (await svc.GetByClassAsync(10)).ToList();
 Assert.Single(byClass);

 var byRoom = (await svc.GetByRoomAsync(1)).ToList();
 Assert.Equal(2, byRoom.Count);

 var byDay = (await svc.GetByDayAsync("Monday")).ToList();
 Assert.Equal(3, byDay.Count);

 // Check availability: overlapping time should be unavailable
 var avail1 = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(9,15,0), new TimeSpan(10,0,0));
 Assert.False(avail1);

 // Non-overlapping should be available
 var avail2 = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(12,0,0), new TimeSpan(13,0,0));
 Assert.True(avail2);

 // Overlap with existing but excluded by id should be available
 var avail3 = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(9,0,0), new TimeSpan(10,30,0), excludeScheduleId:1);
 Assert.True(avail3);

 // Create new schedule
 var newSchedule = new Schedule { ClassId =20, RoomId =1, DayOfWeek = "Monday", StartTime = new TimeSpan(13,0,0), EndTime = new TimeSpan(14,0,0) };
 var createdOk = await svc.CreateAsync(newSchedule);
 Assert.True(createdOk);
 var allAfterCreate = (await svc.GetAllAsync()).ToList();
 Assert.Equal(4, allAfterCreate.Count);
 var created = allAfterCreate.FirstOrDefault(s => s.ClassId ==20);
 Assert.NotNull(created);
 Assert.Equal(4, created!.Id);

 // Update schedule
 created.EndTime = new TimeSpan(14,30,0);
 var updOk = await svc.UpdateAsync(created);
 Assert.True(updOk);
 var fetched = await svc.GetByIdAsync(created.Id);
 Assert.Equal(new TimeSpan(14,30,0), fetched!.EndTime);

 // Delete schedule
 var delOk = await svc.DeleteAsync(created.Id);
 Assert.True(delOk);
 var afterDel = await svc.GetByIdAsync(created.Id);
 Assert.Null(afterDel);
 }
 }
}

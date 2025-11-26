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
    public class RoomAndScheduleServiceTests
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

        #region RoomService Tests

        [Fact]
        public async Task RoomService_GetAll_ReturnsAllRooms()
        {
        // Arrange
 var rooms = new List<Room>
            {
      new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30, IsActive = true },
        new Room { Id = 2, RoomCode = "B202", RoomName = "Room B202", Building = "Building B", Capacity = 50, IsActive = true }
            };
            var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
            var svc = new RoomService(repo);

   // Act
       var result = (await svc.GetAllAsync()).ToList();

    // Assert
    Assert.Equal(2, result.Count);
            Assert.Equal("A101", result[0].RoomCode);
            Assert.Equal("B202", result[1].RoomCode);
     }

        [Fact]
      public async Task RoomService_GetById_ReturnsCorrectRoom()
        {
            // Arrange
   var rooms = new List<Room>
   {
       new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 },
          new Room { Id = 2, RoomCode = "B202", RoomName = "Room B202", Building = "Building B", Capacity = 50 }
        };
    var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
            var svc = new RoomService(repo);

     // Act
            var result = await svc.GetByIdAsync(2);

     // Assert
    Assert.NotNull(result);
            Assert.Equal(2, result.Id);
            Assert.Equal("B202", result.RoomCode);
            Assert.Equal("Building B", result.Building);
        }

        [Fact]
        public async Task RoomService_GetById_ReturnsNull_WhenNotFound()
        {
    // Arrange
     var rooms = new List<Room>
            {
            new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 }
 };
            var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
        var svc = new RoomService(repo);

            // Act
            var result = await svc.GetByIdAsync(999);

  // Assert
     Assert.Null(result);
    }

        [Fact]
        public async Task RoomService_GetByCode_ReturnsCorrectRoom()
    {
     // Arrange
            var rooms = new List<Room>
            {
          new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 },
       new Room { Id = 2, RoomCode = "B202", RoomName = "Room B202", Building = "Building B", Capacity = 50 }
        };
       var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
        var svc = new RoomService(repo);

            // Act
         var result = await svc.GetByCodeAsync("A101");

   // Assert
        Assert.NotNull(result);
 Assert.Equal(1, result.Id);
 Assert.Equal("A101", result.RoomCode);
        }

        [Fact]
        public async Task RoomService_GetByCode_IsCaseInsensitive()
   {
            // Arrange
     var rooms = new List<Room>
            {
            new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 }
          };
  var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
        var svc = new RoomService(repo);

     // Act
       var result = await svc.GetByCodeAsync("a101");

            // Assert
     Assert.NotNull(result);
   Assert.Equal(1, result.Id);
 }

        [Fact]
    public async Task RoomService_GetByBuilding_ReturnsRoomsInBuilding()
     {
    // Arrange
  var rooms = new List<Room>
    {
     new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 },
           new Room { Id = 2, RoomCode = "A102", RoomName = "Room A102", Building = "Building A", Capacity = 40 },
                new Room { Id = 3, RoomCode = "B202", RoomName = "Room B202", Building = "Building B", Capacity = 50 }
            };
      var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
            var svc = new RoomService(repo);

    // Act
      var result = (await svc.GetByBuildingAsync("Building A")).ToList();

          // Assert
            Assert.Equal(2, result.Count);
    Assert.All(result, r => Assert.Equal("Building A", r.Building));
        }

        [Fact]
        public async Task RoomService_GetByBuilding_IsCaseInsensitive()
        {
   // Arrange
            var rooms = new List<Room>
            {
 new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 }
            };
            var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
  var svc = new RoomService(repo);

            // Act
            var result = (await svc.GetByBuildingAsync("building a")).ToList();

    // Assert
      Assert.Single(result);
   }

        [Fact]
        public async Task RoomService_Create_AssignsIdAndAddsRoom()
      {
       // Arrange
       var rooms = new List<Room>
            {
                new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 }
     };
        var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
         var svc = new RoomService(repo);

       var newRoom = new Room { RoomCode = "A102", RoomName = "Room A102", Building = "Building A", Capacity = 40 };

            // Act
    var result = await svc.CreateAsync(newRoom);

          // Assert
 Assert.True(result);
    Assert.Equal(2, newRoom.Id);
            var allRooms = (await repo.GetAllAsync()).ToList();
            Assert.Equal(2, allRooms.Count);
      }

        [Fact]
        public async Task RoomService_Create_AssignsIdOne_WhenListIsEmpty()
        {
    // Arrange
    var rooms = new List<Room>();
        var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
     var svc = new RoomService(repo);

      var newRoom = new Room { RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 };

            // Act
            var result = await svc.CreateAsync(newRoom);

            // Assert
            Assert.True(result);
            Assert.Equal(1, newRoom.Id);
  }

        [Fact]
        public async Task RoomService_Update_UpdatesRoom()
        {
          // Arrange
        var rooms = new List<Room>
        {
    new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 }
        };
 var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
   var svc = new RoomService(repo);

          var room = await repo.GetByIdAsync(1);
            room!.Capacity = 50;
         room.RoomName = "Updated Room A101";

            // Act
     var result = await svc.UpdateAsync(room);

     // Assert
   Assert.True(result);
       var updated = await repo.GetByIdAsync(1);
      Assert.Equal(50, updated!.Capacity);
          Assert.Equal("Updated Room A101", updated.RoomName);
        }

 [Fact]
        public async Task RoomService_Delete_RemovesRoom()
    {
            // Arrange
            var rooms = new List<Room>
        {
   new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 },
           new Room { Id = 2, RoomCode = "B202", RoomName = "Room B202", Building = "Building B", Capacity = 50 }
         };
            var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
         var svc = new RoomService(repo);

      // Act
        var result = await svc.DeleteAsync(1);

            // Assert
            Assert.True(result);
var remaining = (await repo.GetAllAsync()).ToList();
            Assert.Single(remaining);
   Assert.Equal(2, remaining[0].Id);
    }

        [Fact]
        public async Task RoomService_Delete_ReturnsFalse_WhenRoomNotFound()
  {
// Arrange
  var rooms = new List<Room>
            {
   new Room { Id = 1, RoomCode = "A101", RoomName = "Room A101", Building = "Building A", Capacity = 30 }
            };
   var repo = CreateRepoWithData<RoomRepository, Room>(rooms);
        var svc = new RoomService(repo);

   // Act
            var result = await svc.DeleteAsync(999);

        // Assert
      Assert.False(result);
        }

  #endregion

        #region ScheduleService Tests

        [Fact]
        public async Task ScheduleService_GetAll_ReturnsAllSchedules()
        {
            // Arrange
            var schedules = new List<Schedule>
            {
         new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1, IsActive = true },
     new Schedule { Id = 2, ClassId = 1, RoomId = 2, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2, IsActive = true }
        };
            var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
    var svc = new ScheduleService(repo);

  // Act
  var result = (await svc.GetAllAsync()).ToList();

            // Assert
   Assert.Equal(2, result.Count);
        }

        [Fact]
     public async Task ScheduleService_GetById_ReturnsCorrectSchedule()
        {
   // Arrange
            var schedules = new List<Schedule>
     {
   new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 },
 new Schedule { Id = 2, ClassId = 1, RoomId = 2, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2 }
  };
          var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
       var svc = new ScheduleService(repo);

            // Act
  var result = await svc.GetByIdAsync(2);

      // Assert
            Assert.NotNull(result);
         Assert.Equal(2, result.Id);
    Assert.Equal("Tuesday", result.DayOfWeek);
  }

        [Fact]
  public async Task ScheduleService_GetByClassId_ReturnsSchedulesForClass()
        {
      // Arrange
   var schedules = new List<Schedule>
            {
           new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 },
      new Schedule { Id = 2, ClassId = 1, RoomId = 2, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2 },
    new Schedule { Id = 3, ClassId = 2, RoomId = 1, DayOfWeek = "Wednesday", TimeSlot = TimeSlot.Slot3 }
            };
            var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
    var svc = new ScheduleService(repo);

         // Act
          var result = (await svc.GetByClassIdAsync(1)).ToList();

    // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.Equal(1, s.ClassId));
  }

      [Fact]
        public async Task ScheduleService_GetByClass_ReturnsSchedulesForClass()
     {
            // Arrange
            var schedules = new List<Schedule>
  {
      new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 },
     new Schedule { Id = 2, ClassId = 1, RoomId = 2, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2 }
            };
var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
            var svc = new ScheduleService(repo);

        // Act
            var result = (await svc.GetByClassAsync(1)).ToList();

     // Assert
        Assert.Equal(2, result.Count);
        }

        [Fact]
     public async Task ScheduleService_GetByRoom_ReturnsSchedulesForRoom()
{
       // Arrange
    var schedules = new List<Schedule>
     {
        new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 },
             new Schedule { Id = 2, ClassId = 2, RoomId = 1, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2 },
   new Schedule { Id = 3, ClassId = 3, RoomId = 2, DayOfWeek = "Wednesday", TimeSlot = TimeSlot.Slot3 }
            };
 var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
         var svc = new ScheduleService(repo);

            // Act
         var result = (await svc.GetByRoomAsync(1)).ToList();

  // Assert
    Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.Equal(1, s.RoomId));
        }

 [Fact]
    public async Task ScheduleService_GetByDay_ReturnsSchedulesForDay()
        {
          // Arrange
            var schedules = new List<Schedule>
            {
           new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 },
    new Schedule { Id = 2, ClassId = 2, RoomId = 2, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot2 },
   new Schedule { Id = 3, ClassId = 3, RoomId = 1, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot1 }
      };
          var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
     var svc = new ScheduleService(repo);

     // Act
    var result = (await svc.GetByDayAsync("Monday")).ToList();

 // Assert
     Assert.Equal(2, result.Count);
         Assert.All(result, s => Assert.Equal("Monday", s.DayOfWeek));
     }

        [Fact]
        public async Task ScheduleService_Create_AssignsIdAndAddsSchedule()
        {
         // Arrange
    var schedules = new List<Schedule>
            {
                new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 }
 };
     var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
            var svc = new ScheduleService(repo);

            var newSchedule = new Schedule { ClassId = 2, RoomId = 2, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2 };

            // Act
      var result = await svc.CreateAsync(newSchedule);

            // Assert
  Assert.True(result);
            Assert.Equal(2, newSchedule.Id);
     var allSchedules = (await repo.GetAllAsync()).ToList();
        Assert.Equal(2, allSchedules.Count);
        }

  [Fact]
   public async Task ScheduleService_Create_AssignsIdOne_WhenListIsEmpty()
    {
       // Arrange
       var schedules = new List<Schedule>();
    var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
         var svc = new ScheduleService(repo);

            var newSchedule = new Schedule { ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 };

            // Act
      var result = await svc.CreateAsync(newSchedule);

            // Assert
            Assert.True(result);
      Assert.Equal(1, newSchedule.Id);
        }

        [Fact]
        public async Task ScheduleService_Update_UpdatesSchedule()
        {
  // Arrange
            var schedules = new List<Schedule>
   {
                new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1, IsActive = true }
         };
   var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
     var svc = new ScheduleService(repo);

      var schedule = await repo.GetByIdAsync(1);
    schedule!.DayOfWeek = "Friday";
     schedule.TimeSlot = TimeSlot.Slot3;

         // Act
        var result = await svc.UpdateAsync(schedule);

 // Assert
    Assert.True(result);
        var updated = await repo.GetByIdAsync(1);
            Assert.Equal("Friday", updated!.DayOfWeek);
            Assert.Equal(TimeSlot.Slot3, updated.TimeSlot);
        }

   [Fact]
     public async Task ScheduleService_Delete_RemovesSchedule()
        {
            // Arrange
          var schedules = new List<Schedule>
            {
        new Schedule { Id = 1, ClassId = 1, RoomId = 1, DayOfWeek = "Monday", TimeSlot = TimeSlot.Slot1 },
              new Schedule { Id = 2, ClassId = 2, RoomId = 2, DayOfWeek = "Tuesday", TimeSlot = TimeSlot.Slot2 }
     };
            var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
            var svc = new ScheduleService(repo);

            // Act
     var result = await svc.DeleteAsync(1);

   // Assert
    Assert.True(result);
            var remaining = (await repo.GetAllAsync()).ToList();
            Assert.Single(remaining);
            Assert.Equal(2, remaining[0].Id);
        }

        [Fact]
        public async Task ScheduleService_IsRoomAvailable_ReturnsTrue_WhenNoConflict()
        {
            // Arrange
            var schedules = new List<Schedule>
     {
          new Schedule
            {
        Id = 1,
     ClassId = 1,
       RoomId = 1,
           DayOfWeek = "Monday",
    TimeSlot = TimeSlot.Slot1,
      StartTime = new TimeSpan(7, 0, 0),
        EndTime = new TimeSpan(9, 30, 0),
         IsActive = true
  }
      };
          var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
 var svc = new ScheduleService(repo);

         // Act - Check different time slot on same day
         var result = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(10, 0, 0), new TimeSpan(11, 30, 0));

  // Assert
            Assert.True(result);
  }

      [Fact]
        public async Task ScheduleService_IsRoomAvailable_ReturnsTrue_WhenDifferentDay()
        {
        // Arrange
          var schedules = new List<Schedule>
        {
    new Schedule
{
          Id = 1,
      ClassId = 1,
         RoomId = 1,
        DayOfWeek = "Monday",
      TimeSlot = TimeSlot.Slot1,
 StartTime = new TimeSpan(7, 0, 0),
  EndTime = new TimeSpan(9, 30, 0),
         IsActive = true
        }
       };
      var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
          var svc = new ScheduleService(repo);

  // Act - Check same time slot on different day
         var result = await svc.IsRoomAvailableAsync(1, "Tuesday", new TimeSpan(7, 0, 0), new TimeSpan(9, 30, 0));

            // Assert
      Assert.True(result);
    }

        [Fact]
        public async Task ScheduleService_IsRoomAvailable_ReturnsFalse_WhenTimeOverlaps_StartTimeConflict()
        {
          // Arrange
            var schedules = new List<Schedule>
        {
              new Schedule
            {
       Id = 1,
               ClassId = 1,
                 RoomId = 1,
       DayOfWeek = "Monday",
    TimeSlot = TimeSlot.Slot1,
          StartTime = new TimeSpan(7, 0, 0),
  EndTime = new TimeSpan(9, 30, 0),
            IsActive = true
     }
     };
      var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
  var svc = new ScheduleService(repo);

            // Act - New schedule starts during existing schedule
   var result = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(8, 0, 0), new TimeSpan(10, 0, 0));

       // Assert
   Assert.False(result);
        }

        [Fact]
        public async Task ScheduleService_IsRoomAvailable_ReturnsFalse_WhenTimeOverlaps_EndTimeConflict()
        {
       // Arrange
          var schedules = new List<Schedule>
    {
          new Schedule
       {
        Id = 1,
         ClassId = 1,
            RoomId = 1,
       DayOfWeek = "Monday",
         TimeSlot = TimeSlot.Slot1,
        StartTime = new TimeSpan(7, 0, 0),
      EndTime = new TimeSpan(9, 30, 0),
          IsActive = true
    }
      };
            var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
    var svc = new ScheduleService(repo);

            // Act - New schedule ends during existing schedule
            var result = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(6, 0, 0), new TimeSpan(8, 0, 0));

            // Assert
            Assert.False(result);
        }

        [Fact]
      public async Task ScheduleService_IsRoomAvailable_ReturnsFalse_WhenTimeOverlaps_CompleteOverlap()
 {
            // Arrange
        var schedules = new List<Schedule>
     {
     new Schedule
          {
Id = 1,
   ClassId = 1,
           RoomId = 1,
     DayOfWeek = "Monday",
        TimeSlot = TimeSlot.Slot1,
        StartTime = new TimeSpan(7, 0, 0),
              EndTime = new TimeSpan(9, 30, 0),
       IsActive = true
          }
         };
       var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
        var svc = new ScheduleService(repo);

            // Act - New schedule completely overlaps existing schedule
    var result = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(6, 0, 0), new TimeSpan(10, 0, 0));

          // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ScheduleService_IsRoomAvailable_ExcludesSpecifiedSchedule()
        {
            // Arrange
          var schedules = new List<Schedule>
   {
    new Schedule
                {
     Id = 1,
        ClassId = 1,
            RoomId = 1,
            DayOfWeek = "Monday",
     TimeSlot = TimeSlot.Slot1,
            StartTime = new TimeSpan(7, 0, 0),
      EndTime = new TimeSpan(9, 30, 0),
     IsActive = true
   }
            };
            var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
            var svc = new ScheduleService(repo);

      // Act - Check availability excluding the schedule with ID 1 (useful for updates)
        var result = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(7, 0, 0), new TimeSpan(9, 30, 0), excludeScheduleId: 1);

            // Assert
 Assert.True(result); // Should return true because we excluded the conflicting schedule
        }

 [Fact]
      public async Task ScheduleService_IsRoomAvailable_IgnoresInactiveSchedules()
        {
          // Arrange
            var schedules = new List<Schedule>
            {
new Schedule
         {
         Id = 1,
         ClassId = 1,
            RoomId = 1,
       DayOfWeek = "Monday",
       TimeSlot = TimeSlot.Slot1,
     StartTime = new TimeSpan(7, 0, 0),
   EndTime = new TimeSpan(9, 30, 0),
        IsActive = false // Inactive schedule
   }
 };
      var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
 var svc = new ScheduleService(repo);

     // Act - Check same time slot, but existing schedule is inactive
     var result = await svc.IsRoomAvailableAsync(1, "Monday", new TimeSpan(7, 0, 0), new TimeSpan(9, 30, 0));

          // Assert
            Assert.True(result); // Should return true because inactive schedules don't count
        }

        [Fact]
        public async Task ScheduleService_IsRoomAvailable_IsCaseInsensitive_ForDayOfWeek()
        {
          // Arrange
         var schedules = new List<Schedule>
       {
           new Schedule
  {
           Id = 1,
       ClassId = 1,
                    RoomId = 1,
   DayOfWeek = "Monday",
           TimeSlot = TimeSlot.Slot1,
           StartTime = new TimeSpan(7, 0, 0),
     EndTime = new TimeSpan(9, 30, 0),
            IsActive = true
     }
      };
        var repo = CreateRepoWithData<ScheduleRepository, Schedule>(schedules);
            var svc = new ScheduleService(repo);

   // Act - Use lowercase "monday"
          var result = await svc.IsRoomAvailableAsync(1, "monday", new TimeSpan(7, 0, 0), new TimeSpan(9, 30, 0));

       // Assert
Assert.False(result); // Should detect conflict regardless of case
        }

     #endregion
    }
}

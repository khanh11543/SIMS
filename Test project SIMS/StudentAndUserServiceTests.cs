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
    public class StudentAndUserServiceTests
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
    user.Id = 99;
                return Task.FromResult(user);
    }
public Task<bool> ValidateUserRoleAsync(int userId, UserRole requiredRole) => Task.FromResult(false);
    }

   #region StudentService Tests

        [Fact]
    public async Task StudentService_GetAll_ReturnsOnlyActiveStudents()
      {
            // Arrange
  var students = new List<Student>
            {
            new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true },
                new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", IsActive = true },
       new Student { Id = 3, StudentCode = "S003", FullName = "Bob Inactive", Email = "bob@test.com", Major = "CS", IsActive = false }
 };
            var repo = CreateRepoWithData<StudentRepository, Student>(students);
      var auth = new DummyAuthService();
     var svc = new StudentService(repo, auth);

            // Act
       var result = (await svc.GetAllStudentsAsync()).ToList();

        // Assert
         Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.True(s.IsActive));
            Assert.DoesNotContain(result, s => s.StudentCode == "S003");
        }

        [Fact]
        public async Task StudentService_GetById_ReturnsCorrectStudent()
      {
            // Arrange
     var students = new List<Student>
            {
              new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" },
        new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT" }
         };
    var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
        var svc = new StudentService(repo, auth);

      // Act
       var result = await svc.GetStudentByIdAsync(2);

   // Assert
   Assert.NotNull(result);
         Assert.Equal(2, result.Id);
       Assert.Equal("S002", result.StudentCode);
            Assert.Equal("Jane Smith", result.FullName);
        }

        [Fact]
        public async Task StudentService_GetById_ReturnsNull_WhenNotFound()
        {
          // Arrange
            var students = new List<Student>
            {
      new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" }
            };
       var repo = CreateRepoWithData<StudentRepository, Student>(students);
     var auth = new DummyAuthService();
            var svc = new StudentService(repo, auth);

            // Act
            var result = await svc.GetStudentByIdAsync(999);

 // Assert
   Assert.Null(result);
        }

        [Fact]
        public async Task StudentService_GetByCode_ReturnsCorrectStudent()
  {
       // Arrange
            var students = new List<Student>
       {
  new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" },
       new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT" }
  };
            var repo = CreateRepoWithData<StudentRepository, Student>(students);
      var auth = new DummyAuthService();
       var svc = new StudentService(repo, auth);

   // Act
    var result = await svc.GetStudentByCodeAsync("S001");

            // Assert
          Assert.NotNull(result);
  Assert.Equal(1, result.Id);
    Assert.Equal("S001", result.StudentCode);
        }

  [Fact]
        public async Task StudentService_GetByUserId_ReturnsCorrectStudent()
     {
      // Arrange
   var students = new List<Student>
            {
    new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", UserId = 10 },
           new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", UserId = 20 }
    };
       var repo = CreateRepoWithData<StudentRepository, Student>(students);
          var auth = new DummyAuthService();
            var svc = new StudentService(repo, auth);

            // Act
            var result = await svc.GetStudentByUserIdAsync(20);

      // Assert
            Assert.NotNull(result);
         Assert.Equal(2, result.Id);
     Assert.Equal(20, result.UserId);
  }

        [Fact]
        public async Task StudentService_Create_AssignsIdAndCreatesStudent()
    {
  // Arrange
 var students = new List<Student>
            {
     new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" }
        };
            var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
            var svc = new StudentService(repo, auth);

            var newStudent = new Student { StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT" };

    // Act
            var result = await svc.CreateStudentAsync(newStudent);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
      Assert.Equal("S002", result.StudentCode);
          var allStudents = (await repo.GetAllAsync()).ToList();
       Assert.Equal(2, allStudents.Count);
        }

        [Fact]
   public async Task StudentService_Create_CreatesUserAccount_WhenAuthSucceeds()
        {
       // Arrange
      var students = new List<Student>();
   var repo = CreateRepoWithData<StudentRepository, Student>(students);
     var auth = new DummyAuthService();
          var svc = new StudentService(repo, auth);

  var newStudent = new Student { StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" };

            // Act
   var result = await svc.CreateStudentAsync(newStudent);

    // Assert
   Assert.Equal(99, result.UserId);
            Assert.Single(auth.CreatedUsers);
            var (user, password) = auth.CreatedUsers[0];
   Assert.Equal("john@test.com", user.Username);
            Assert.Equal(UserRole.Student, user.Role);
 Assert.Equal("123456", password);
        }

     [Fact]
        public async Task StudentService_Create_StillCreatesStudent_WhenUserCreationFails()
    {
       // Arrange
   var students = new List<Student>();
      var repo = CreateRepoWithData<StudentRepository, Student>(students);
 var auth = new DummyAuthService { ThrowOnCreate = true };
    var svc = new StudentService(repo, auth);

     var newStudent = new Student { StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" };

            // Act
            var result = await svc.CreateStudentAsync(newStudent);

  // Assert
       Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Null(result.UserId);
    Assert.Empty(auth.CreatedUsers);
        }

        [Fact]
        public async Task StudentService_Create_ThrowsException_WhenStudentCodeExists()
    {
      // Arrange
 var students = new List<Student>
            {
         new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true }
      };
   var repo = CreateRepoWithData<StudentRepository, Student>(students);
     var auth = new DummyAuthService();
var svc = new StudentService(repo, auth);

     var newStudent = new Student { StudentCode = "S001", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT" };

            // Act & Assert
      var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CreateStudentAsync(newStudent));
    Assert.Contains("already exists", exception.Message);
        }

        [Fact]
    public async Task StudentService_Update_UpdatesStudentSuccessfully()
      {
            // Arrange
            var students = new List<Student>
  {
    new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", GPA = 3.5 }
 };
      var repo = CreateRepoWithData<StudentRepository, Student>(students);
 var auth = new DummyAuthService();
       var svc = new StudentService(repo, auth);

            var student = await repo.GetByIdAsync(1);
       student!.GPA = 3.8;
       student.Major = "Software Engineering";

     // Act
 var result = await svc.UpdateStudentAsync(student);

  // Assert
            Assert.Equal(3.8, result.GPA);
          Assert.Equal("Software Engineering", result.Major);
    var updated = await repo.GetByIdAsync(1);
       Assert.Equal(3.8, updated!.GPA);
   }

        [Fact]
 public async Task StudentService_Update_ThrowsException_WhenStudentNotFound()
    {
            // Arrange
        var students = new List<Student>
  {
      new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" }
   };
      var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
 var svc = new StudentService(repo, auth);

    var nonExistentStudent = new Student { Id = 999, StudentCode = "S999", FullName = "Ghost", Email = "ghost@test.com", Major = "Unknown" };

            // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => svc.UpdateStudentAsync(nonExistentStudent));
   Assert.Contains("not found", exception.Message);
        }

        [Fact]
   public async Task StudentService_Delete_SoftDeletesStudent()
  {
            // Arrange
   var students = new List<Student>
            {
    new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true },
  new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", IsActive = true }
            };
          var repo = CreateRepoWithData<StudentRepository, Student>(students);
       var auth = new DummyAuthService();
       var svc = new StudentService(repo, auth);

         // Act
         var result = await svc.DeleteStudentAsync(1);

          // Assert
     Assert.True(result);
    var deleted = await repo.GetByIdAsync(1);
  Assert.NotNull(deleted);
       Assert.False(deleted!.IsActive);
        }

        [Fact]
        public async Task StudentService_Delete_ReturnsFalse_WhenStudentNotFound()
        {
       // Arrange
   var students = new List<Student>
            {
 new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS" }
  };
   var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
      var svc = new StudentService(repo, auth);

   // Act
            var result = await svc.DeleteStudentAsync(999);

        // Assert
            Assert.False(result);
      }

        [Fact]
        public async Task StudentService_StudentCodeExists_ReturnsTrue_WhenActiveStudentExists()
 {
        // Arrange
       var students = new List<Student>
    {
    new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true }
    };
         var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
            var svc = new StudentService(repo, auth);

  // Act
       var result = await svc.StudentCodeExistsAsync("S001");

// Assert
            Assert.True(result);
  }

        [Fact]
        public async Task StudentService_StudentCodeExists_ReturnsFalse_WhenStudentIsInactive()
    {
            // Arrange
            var students = new List<Student>
          {
            new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = false }
        };
 var repo = CreateRepoWithData<StudentRepository, Student>(students);
         var auth = new DummyAuthService();
    var svc = new StudentService(repo, auth);

            // Act
     var result = await svc.StudentCodeExistsAsync("S001");

            // Assert
     Assert.False(result);
        }

        [Fact]
        public async Task StudentService_Search_ReturnsAllStudents_WhenSearchTermIsEmpty()
        {
      // Arrange
     var students = new List<Student>
    {
         new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true },
        new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", IsActive = true }
            };
     var repo = CreateRepoWithData<StudentRepository, Student>(students);
    var auth = new DummyAuthService();
            var svc = new StudentService(repo, auth);

    // Act
            var result = (await svc.SearchStudentsAsync("")).ToList();

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task StudentService_Search_FiltersByStudentCode()
     {
            // Arrange
       var students = new List<Student>
            {
     new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true },
         new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", IsActive = true },
          new Student { Id = 3, StudentCode = "T001", FullName = "Bob Test", Email = "bob@test.com", Major = "CS", IsActive = true }
  };
            var repo = CreateRepoWithData<StudentRepository, Student>(students);
     var auth = new DummyAuthService();
            var svc = new StudentService(repo, auth);

        // Act
            var result = (await svc.SearchStudentsAsync("S00")).ToList();

  // Assert
          Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.StartsWith("S00", s.StudentCode));
}

        [Fact]
        public async Task StudentService_Search_FiltersByFullName()
 {
  // Arrange
          var students = new List<Student>
            {
     new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true },
         new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", IsActive = true },
                new Student { Id = 3, StudentCode = "S003", FullName = "Johnny Walker", Email = "johnny@test.com", Major = "CS", IsActive = true }
            };
     var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
      var svc = new StudentService(repo, auth);

            // Act
        var result = (await svc.SearchStudentsAsync("john")).ToList();

         // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.Contains("john", s.FullName, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task StudentService_Search_FiltersByEmail()
 {
            // Arrange
        var students = new List<Student>
 {
      new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@example.com", Major = "CS", IsActive = true },
         new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "IT", IsActive = true }
        };
var repo = CreateRepoWithData<StudentRepository, Student>(students);
     var auth = new DummyAuthService();
     var svc = new StudentService(repo, auth);

 // Act
         var result = (await svc.SearchStudentsAsync("example")).ToList();

            // Assert
  Assert.Single(result);
            Assert.Contains("example", result[0].Email);
        }

        [Fact]
     public async Task StudentService_Search_FiltersByMajor()
{
            // Arrange
            var students = new List<Student>
         {
     new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "Computer Science", IsActive = true },
                new Student { Id = 2, StudentCode = "S002", FullName = "Jane Smith", Email = "jane@test.com", Major = "Information Technology", IsActive = true },
 new Student { Id = 3, StudentCode = "S003", FullName = "Bob Test", Email = "bob@test.com", Major = "Computer Engineering", IsActive = true }
   };
          var repo = CreateRepoWithData<StudentRepository, Student>(students);
            var auth = new DummyAuthService();
        var svc = new StudentService(repo, auth);

   // Act
         var result = (await svc.SearchStudentsAsync("computer")).ToList();

    // Assert
        Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.Contains("computer", s.Major, StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task StudentService_Search_IsCaseInsensitive()
      {
  // Arrange
 var students = new List<Student>
            {
     new Student { Id = 1, StudentCode = "S001", FullName = "John Doe", Email = "john@test.com", Major = "CS", IsActive = true }
   };
            var repo = CreateRepoWithData<StudentRepository, Student>(students);
    var auth = new DummyAuthService();
       var svc = new StudentService(repo, auth);

         // Act
          var resultUpper = (await svc.SearchStudentsAsync("JOHN")).ToList();
  var resultLower = (await svc.SearchStudentsAsync("john")).ToList();

            // Assert
       Assert.Single(resultUpper);
  Assert.Single(resultLower);
   }

        #endregion

        #region UserService Tests

        [Fact]
        public async Task UserService_GetAll_ReturnsOnlyActiveUsers_ByDefault()
        {
   // Arrange
            var users = new List<User>
            {
                new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true },
     new User { Id = 2, Username = "user2", Email = "user2@test.com", FullName = "User Two", Role = UserRole.Lecturer, IsActive = true },
        new User { Id = 3, Username = "user3", Email = "user3@test.com", FullName = "User Three", Role = UserRole.Admin, IsActive = false }
};
            var repo = CreateRepoWithData<UserRepository, User>(users);
      var svc = new UserService(repo);

            // Act
            var result = (await svc.GetAllUsersAsync()).ToList();

      // Assert
            Assert.Equal(2, result.Count);
     Assert.All(result, u => Assert.True(u.IsActive));
        }

        [Fact]
        public async Task UserService_GetAll_ReturnsAllUsers_WhenIncludeInactiveIsTrue()
        {
        // Arrange
     var users = new List<User>
            {
                new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true },
        new User { Id = 2, Username = "user2", Email = "user2@test.com", FullName = "User Two", Role = UserRole.Lecturer, IsActive = false }
    };
      var repo = CreateRepoWithData<UserRepository, User>(users);
     var svc = new UserService(repo);

      // Act
            var result = (await svc.GetAllUsersAsync(includeInactive: true)).ToList();

          // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
    public async Task UserService_GetById_ReturnsCorrectUser()
        {
 // Arrange
     var users = new List<User>
            {
          new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student },
         new User { Id = 2, Username = "user2", Email = "user2@test.com", FullName = "User Two", Role = UserRole.Lecturer }
   };
     var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

      // Act
          var result = await svc.GetByIdAsync(2);

        // Assert
            Assert.NotNull(result);
      Assert.Equal(2, result.Id);
       Assert.Equal("user2", result.Username);
    }

     [Fact]
        public async Task UserService_GetByUsername_ReturnsCorrectUser()
        {
            // Arrange
            var users = new List<User>
  {
                new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true },
       new User { Id = 2, Username = "user2", Email = "user2@test.com", FullName = "User Two", Role = UserRole.Lecturer, IsActive = true }
        };
            var repo = CreateRepoWithData<UserRepository, User>(users);
       var svc = new UserService(repo);

            // Act
     var result = await svc.GetByUsernameAsync("user1");

 // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
   Assert.Equal("user1", result.Username);
        }

    [Fact]
        public async Task UserService_GetByEmail_ReturnsCorrectUser()
      {
  // Arrange
            var users = new List<User>
      {
       new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true },
        new User { Id = 2, Username = "user2", Email = "user2@test.com", FullName = "User Two", Role = UserRole.Lecturer, IsActive = true }
            };
       var repo = CreateRepoWithData<UserRepository, User>(users);
          var svc = new UserService(repo);

            // Act
 var result = await svc.GetByEmailAsync("user2@test.com");

          // Assert
            Assert.NotNull(result);
     Assert.Equal(2, result.Id);
            Assert.Equal("user2@test.com", result.Email);
        }

 [Fact]
  public async Task UserService_GetByEmail_IsCaseInsensitive()
     {
  // Arrange
     var users = new List<User>
   {
         new User { Id = 1, Username = "user1", Email = "User1@Test.Com", FullName = "User One", Role = UserRole.Student, IsActive = true }
       };
         var repo = CreateRepoWithData<UserRepository, User>(users);
      var svc = new UserService(repo);

            // Act
            var result = await svc.GetByEmailAsync("user1@test.com");

     // Assert
     Assert.NotNull(result);
    Assert.Equal(1, result.Id);
}

        [Fact]
        public async Task UserService_GetByEmail_ReturnsNull_WhenUserIsInactive()
        {
    // Arrange
    var users = new List<User>
            {
          new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = false }
       };
        var repo = CreateRepoWithData<UserRepository, User>(users);
     var svc = new UserService(repo);

            // Act
      var result = await svc.GetByEmailAsync("user1@test.com");

    // Assert
            Assert.Null(result);
        }

  [Fact]
        public async Task UserService_Create_AssignsIdAndCreatesUser()
  {
            // Arrange
            var users = new List<User>
     {
       new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
        };
 var repo = CreateRepoWithData<UserRepository, User>(users);
      var svc = new UserService(repo);

          var newUser = new User { Username = "user2", Email = "user2@test.com", FullName = "User Two", Role = UserRole.Lecturer };

    // Act
  var result = await svc.CreateAsync(newUser);

            // Assert
            Assert.True(result);
  Assert.Equal(2, newUser.Id);
            Assert.True(newUser.IsActive);
          Assert.True(newUser.CreatedAt != default);
 var allUsers = (await repo.GetAllAsync()).ToList();
         Assert.Equal(2, allUsers.Count);
      }

    [Fact]
      public async Task UserService_Update_UpdatesUserSuccessfully()
        {
    // Arrange
         var users = new List<User>
     {
      new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
            };
          var repo = CreateRepoWithData<UserRepository, User>(users);
        var svc = new UserService(repo);

            var user = await repo.GetByIdAsync(1);
            user!.FullName = "Updated User One";
        user.Email = "updated@test.com";

       // Act
     var result = await svc.UpdateAsync(user);

         // Assert
          Assert.True(result);
   var updated = await repo.GetByIdAsync(1);
            Assert.Equal("Updated User One", updated!.FullName);
    Assert.Equal("updated@test.com", updated.Email);
     }

    [Fact]
   public async Task UserService_SoftDelete_DeactivatesUser()
        {
            // Arrange
   var users = new List<User>
            {
        new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true }
  };
        var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

            // Act
 var result = await svc.SoftDeleteAsync(1);

            // Assert
    Assert.True(result);
            var deleted = await repo.GetByIdAsync(1);
       Assert.NotNull(deleted);
            Assert.False(deleted!.IsActive);
        }

   [Fact]
        public async Task UserService_SoftDelete_ReturnsFalse_WhenUserNotFound()
        {
          // Arrange
     var users = new List<User>
            {
   new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
        };
      var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

   // Act
    var result = await svc.SoftDeleteAsync(999);

     // Assert
            Assert.False(result);
        }

        [Fact]
   public async Task UserService_SoftDelete_ReturnsFalse_WhenUserAlreadyInactive()
        {
      // Arrange
            var users = new List<User>
            {
 new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = false }
       };
            var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

            // Act
            var result = await svc.SoftDeleteAsync(1);

       // Assert
            Assert.False(result);
      }

        [Fact]
        public async Task UserService_Restore_ReactivatesUser()
        {
    // Arrange
    var users = new List<User>
  {
  new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = false }
            };
    var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

    // Act
     var result = await svc.RestoreAsync(1);

        // Assert
            Assert.True(result);
            var restored = await repo.GetByIdAsync(1);
            Assert.NotNull(restored);
   Assert.True(restored!.IsActive);
      }

        [Fact]
      public async Task UserService_Restore_ReturnsFalse_WhenUserNotFound()
        {
      // Arrange
            var users = new List<User>
          {
        new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
   };
     var repo = CreateRepoWithData<UserRepository, User>(users);
    var svc = new UserService(repo);

  // Act
            var result = await svc.RestoreAsync(999);

  // Assert
    Assert.False(result);
        }

        [Fact]
     public async Task UserService_Restore_ReturnsFalse_WhenUserAlreadyActive()
        {
   // Arrange
        var users = new List<User>
 {
  new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true }
     };
            var repo = CreateRepoWithData<UserRepository, User>(users);
  var svc = new UserService(repo);

        // Act
        var result = await svc.RestoreAsync(1);

   // Assert
   Assert.False(result);
        }

        [Fact]
        public async Task UserService_UsernameExists_ReturnsTrue_WhenUsernameExists()
        {
      // Arrange
        var users = new List<User>
            {
      new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true }
   };
            var repo = CreateRepoWithData<UserRepository, User>(users);
   var svc = new UserService(repo);

         // Act
            var result = await svc.UsernameExistsAsync("user1");

   // Assert
            Assert.True(result);
        }

        [Fact]
   public async Task UserService_UsernameExists_IsCaseInsensitive()
        {
            // Arrange
     var users = new List<User>
     {
   new User { Id = 1, Username = "User1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true }
       };
            var repo = CreateRepoWithData<UserRepository, User>(users);
     var svc = new UserService(repo);

     // Act
       var result = await svc.UsernameExistsAsync("user1");

            // Assert
            Assert.True(result);
        }

        [Fact]
    public async Task UserService_UsernameExists_ReturnsFalse_WhenUsernameDoesNotExist()
        {
            // Arrange
   var users = new List<User>
            {
    new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
      };
         var repo = CreateRepoWithData<UserRepository, User>(users);
     var svc = new UserService(repo);

            // Act
      var result = await svc.UsernameExistsAsync("user999");

     // Assert
      Assert.False(result);
    }

        [Fact]
        public async Task UserService_UsernameExists_ExcludesSpecifiedUser()
     {
            // Arrange
            var users = new List<User>
  {
    new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
 };
var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

  // Act
   var result = await svc.UsernameExistsAsync("user1", excludeId: 1);

            // Assert
            Assert.False(result); // Should return false because we excluded the user with ID 1
        }

        [Fact]
        public async Task UserService_EmailExists_ReturnsTrue_WhenEmailExists()
        {
      // Arrange
        var users = new List<User>
 {
    new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student, IsActive = true }
 };
var repo = CreateRepoWithData<UserRepository, User>(users);
          var svc = new UserService(repo);

    // Act
            var result = await svc.EmailExistsAsync("user1@test.com");

            // Assert
   Assert.True(result);
      }

      [Fact]
      public async Task UserService_EmailExists_IsCaseInsensitive()
        {
            // Arrange
        var users = new List<User>
            {
  new User { Id = 1, Username = "user1", Email = "User1@Test.Com", FullName = "User One", Role = UserRole.Student, IsActive = true }
            };
          var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

 // Act
   var result = await svc.EmailExistsAsync("user1@test.com");

    // Assert
     Assert.True(result);
  }

[Fact]
      public async Task UserService_EmailExists_ReturnsFalse_WhenEmailDoesNotExist()
        {
            // Arrange
var users = new List<User>
   {
                new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
            };
            var repo = CreateRepoWithData<UserRepository, User>(users);
  var svc = new UserService(repo);

      // Act
         var result = await svc.EmailExistsAsync("nonexistent@test.com");

      // Assert
            Assert.False(result);
      }

     [Fact]
        public async Task UserService_EmailExists_ExcludesSpecifiedUser()
    {
            // Arrange
  var users = new List<User>
   {
         new User { Id = 1, Username = "user1", Email = "user1@test.com", FullName = "User One", Role = UserRole.Student }
         };
            var repo = CreateRepoWithData<UserRepository, User>(users);
            var svc = new UserService(repo);

     // Act
var result = await svc.EmailExistsAsync("user1@test.com", excludeId: 1);

      // Assert
          Assert.False(result); // Should return false because we excluded the user with ID 1
        }

    #endregion
  }
}

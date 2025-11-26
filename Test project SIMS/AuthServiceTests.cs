using System.Threading.Tasks;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;
using SIMS.Services;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;
using System.Collections.Generic;
using SIMS.Helpers;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using System.Linq;

namespace Test_project_SIMS
{
 public class AuthServiceTests
 {
 private UserRepository CreateInMemoryUserRepository(List<User> initialData)
 {
 var repo = new UserRepository(new DummyCsvAccess<User>(), new ConfigurationBuilder().Build());
 // set protected _data field
 var field = typeof(SIMS.Repositories.CsvRepository<User>).GetField("_data", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy);
 field!.SetValue(repo, initialData);
 return repo;
 }

 private class DummyCsvAccess<T> : SIMS.Interfaces.ICsvDataAccess<T> where T : class
 {
 public Task<List<T>> ReadAsync(string filePath) => Task.FromResult(new List<T>());
 public Task WriteAsync(string filePath, List<T> data) => Task.CompletedTask;
 }

 [Fact]
 public async Task Authenticate_WithValidCredentials_ReturnsUser()
 {
 var users = new List<User>();
 var repo = CreateInMemoryUserRepository(users);
 var logger = new NullLogger<AuthService>();
 var auth = new AuthService(repo, logger);

 var user = new User { Id =1, Username = "jdoe", PasswordHash = PasswordHasher.HashPassword("secret"), IsActive = true };
 users.Add(user);

 var result = await auth.AuthenticateAsync("jdoe", "secret");
 Assert.NotNull(result);
 Assert.Equal(user.Username, result!.Username);
 }

 [Fact]
 public async Task Authenticate_WithInvalidPassword_ReturnsNull()
 {
 var users = new List<User>();
 var repo = CreateInMemoryUserRepository(users);
 var logger = new NullLogger<AuthService>();
 var auth = new AuthService(repo, logger);

 var user = new User { Id =2, Username = "asmith", PasswordHash = PasswordHasher.HashPassword("pass1"), IsActive = true };
 users.Add(user);

 var result = await auth.AuthenticateAsync("asmith", "wrongpass");
 Assert.Null(result);
 }

 [Fact]
 public async Task Authenticate_InactiveUser_ReturnsNull()
 {
 var users = new List<User>();
 var repo = CreateInMemoryUserRepository(users);
 var logger = new NullLogger<AuthService>();
 var auth = new AuthService(repo, logger);

 var user = new User { Id =3, Username = "inactive", PasswordHash = PasswordHasher.HashPassword("pw"), IsActive = false };
 users.Add(user);

 var result = await auth.AuthenticateAsync("inactive", "pw");
 Assert.Null(result);
 }

 [Fact]
 public async Task CreateUserAsync_CreatesUserAndHashesPassword()
 {
 var users = new List<User>();
 var repo = CreateInMemoryUserRepository(users);
 var logger = new NullLogger<AuthService>();
 var auth = new AuthService(repo, logger);

 var newUser = new User { Username = "newuser", Email = "n@e.com", FullName = "New User", Role = UserRole.Student };
 var created = await auth.CreateUserAsync(newUser, "mypw");

 Assert.Equal(1, created.Id);
 Assert.True(!string.IsNullOrWhiteSpace(created.PasswordHash));
 Assert.True(PasswordHasher.VerifyPassword("mypw", created.PasswordHash));
 Assert.True(created.IsActive);
 }

 [Fact]
 public async Task ValidateUserRoleAsync_ReturnsTrueForSufficientRole()
 {
 var users = new List<User>();
 var repo = CreateInMemoryUserRepository(users);
 var logger = new NullLogger<AuthService>();
 var auth = new AuthService(repo, logger);

 var user = new User { Id =5, Username = "lect1", PasswordHash = PasswordHasher.HashPassword("x"), IsActive = true, Role = UserRole.Lecturer };
 users.Add(user);

 var ok = await auth.ValidateUserRoleAsync(5, UserRole.Student);
 Assert.True(ok);

 var notOk = await auth.ValidateUserRoleAsync(5, UserRole.Admin);
 Assert.False(notOk);
 }
 }
}

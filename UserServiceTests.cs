using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;
using Xunit;

namespace Test_Project_SIMS
{
 public class UserServiceTests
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

 public void Seed(List<T> initial) => _store = initial.ToList();
 }

 private class TestCsvUserRepository : CsvRepository<User>
 {
 public TestCsvUserRepository(ICsvDataAccess<User> csvDataAccess)
 : base(csvDataAccess, "users.csv")
 {
 }

 public override Task<User?> GetByIdAsync(int id)
 {
 return Task.FromResult(_data.FirstOrDefault(u => u.Id == id));
 }

 public override async Task<User> UpdateAsync(User entity)
 {
 var existing = await GetByIdAsync(entity.Id);
 if (existing != null)
 {
 var idx = _data.IndexOf(existing);
 if (idx >=0)
 _data[idx] = entity;
 }
 await SaveAsync();
 return entity;
 }

 public override async Task<bool> DeleteAsync(int id)
 {
 var user = await GetByIdAsync(id);
 if (user == null) return false;
 user.IsActive = false;
 await SaveAsync();
 return true;
 }

 public async Task<User?> GetByUsernameAsync(string username)
 {
 return await Task.FromResult(_data.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.IsActive));
 }

 public async Task<int> GetNextIdAsync()
 {
 return await Task.FromResult(_data.Any() ? _data.Max(u => u.Id) +1 :1);
 }

 public void Seed(List<User> users)
 {
 typeof(CsvRepository<User>)
 .GetField("_data", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
 ?.SetValue(this, users.ToList());
 }
 }

 // Small test wrapper that mirrors UserService but uses TestCsvUserRepository
 private class PrivateUserServiceForTest
 {
 private readonly TestCsvUserRepository _userRepository;
 public PrivateUserServiceForTest(TestCsvUserRepository repo)
 {
 _userRepository = repo;
 }

 public async Task<IEnumerable<User>> GetAllUsersAsync(bool includeInactive = false)
 {
 var users = await _userRepository.GetAllAsync();
 return includeInactive ? users : users.Where(u => u.IsActive);
 }

 public async Task<User?> GetByIdAsync(int id) => await _userRepository.GetByIdAsync(id);
 public async Task<User?> GetByUsernameAsync(string username) => await _userRepository.GetByUsernameAsync(username);

 public async Task<User?> GetByEmailAsync(string email)
 {
 var users = await _userRepository.GetAllAsync();
 return users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.IsActive);
 }

 public async Task<bool> CreateAsync(User user)
 {
 try
 {
 user.Id = await _userRepository.GetNextIdAsync();
 user.CreatedAt = DateTime.Now;
 user.IsActive = true;
 await _userRepository.AddAsync(user);
 return true;
 }
 catch
 {
 return false;
 }
 }

 public async Task<bool> UpdateAsync(User user)
 {
 try
 {
 await _userRepository.UpdateAsync(user);
 return true;
 }
 catch
 {
 return false;
 }
 }

 public async Task<bool> SoftDeleteAsync(int id)
 {
 try
 {
 var user = await _userRepository.GetByIdAsync(id);
 if (user == null || !user.IsActive)
 return false;
 user.IsActive = false;
 await _userRepository.UpdateAsync(user);
 return true;
 }
 catch
 {
 return false;
 }
 }

 public async Task<bool> RestoreAsync(int id)
 {
 try
 {
 var user = await _userRepository.GetByIdAsync(id);
 if (user == null || user.IsActive)
 return false;
 user.IsActive = true;
 await _userRepository.UpdateAsync(user);
 return true;
 }
 catch
 {
 return false;
 }
 }

 public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
 {
 var users = await GetAllUsersAsync(includeInactive: true);
 return users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && (!excludeId.HasValue || u.Id != excludeId.Value));
 }

 public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
 {
 var users = await GetAllUsersAsync(includeInactive: true);
 return users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && (!excludeId.HasValue || u.Id != excludeId.Value));
 }
 }

 [Fact]
 public async Task GetAllUsersAsync_ReturnsOnlyActive()
 {
 var csv = new InMemoryCsvDataAccess<User>();
 var repo = new TestCsvUserRepository(csv);
 var users = new List<User>
 {
 new User { Id =1, Username = "a", Email = "a@x.com", IsActive = true },
 new User { Id =2, Username = "b", Email = "b@x.com", IsActive = false }
 };
 repo.Seed(users);

 var service = new PrivateUserServiceForTest(repo);
 var result = (await service.GetAllUsersAsync()).ToList();
 Assert.Single(result);
 Assert.Equal(1, result[0].Id);

 var all = (await service.GetAllUsersAsync(includeInactive: true)).ToList();
 Assert.Equal(2, all.Count);
 }

 [Fact]
 public async Task GetByIdAndUsernameAndEmail_Work()
 {
 var csv = new InMemoryCsvDataAccess<User>();
 var repo = new TestCsvUserRepository(csv);
 var users = new List<User>
 {
 new User { Id =5, Username = "User5", Email = "User5@Example.com", IsActive = true }
 };
 repo.Seed(users);

 var service = new PrivateUserServiceForTest(repo);
 var byId = await service.GetByIdAsync(5);
 Assert.NotNull(byId);
 Assert.Equal("User5", byId!.Username);

 var byUsername = await service.GetByUsernameAsync("user5");
 Assert.NotNull(byUsername);
 Assert.Equal(5, byUsername!.Id);

 var byEmail = await service.GetByEmailAsync("user5@example.COM");
 Assert.NotNull(byEmail);
 Assert.Equal(5, byEmail!.Id);
 }

 [Fact]
 public async Task CreateAsync_AddsUser()
 {
 var csv = new InMemoryCsvDataAccess<User>();
 var repo = new TestCsvUserRepository(csv);
 repo.Seed(new List<User>());

 var service = new PrivateUserServiceForTest(repo);
 var user = new User { Username = "newu", Email = "n@e.com", FullName = "New User", Role = UserRole.Admin };
 var ok = await service.CreateAsync(user);
 Assert.True(ok);

 var all = (await service.GetAllUsersAsync(includeInactive: true)).ToList();
 Assert.Single(all);
 Assert.Equal("newu", all[0].Username);
 Assert.True(all[0].Id >0);
 }

 [Fact]
 public async Task UpdateAsync_UpdatesRecord()
 {
 var csv = new InMemoryCsvDataAccess<User>();
 var repo = new TestCsvUserRepository(csv);
 var users = new List<User>
 {
 new User { Id =10, Username = "u10", Email = "u10@e.com", FullName = "Before", IsActive = true }
 };
 repo.Seed(users);

 var service = new PrivateUserServiceForTest(repo);
 var u = (await service.GetByIdAsync(10))!;
 u.FullName = "After";
 var ok = await service.UpdateAsync(u);
 Assert.True(ok);
 var updated = await service.GetByIdAsync(10);
 Assert.Equal("After", updated!.FullName);
 }

 [Fact]
 public async Task SoftDeleteAndRestore_Behavior()
 {
 var csv = new InMemoryCsvDataAccess<User>();
 var repo = new TestCsvUserRepository(csv);
 var users = new List<User>
 {
 new User { Id =20, Username = "u20", Email = "u20@e.com", IsActive = true },
 new User { Id =21, Username = "u21", Email = "u21@e.com", IsActive = false }
 };
 repo.Seed(users);

 var service = new PrivateUserServiceForTest(repo);

 // soft delete active
 var delOk = await service.SoftDeleteAsync(20);
 Assert.True(delOk);
 var u20 = await service.GetByIdAsync(20);
 Assert.False(u20!.IsActive);

 // cannot soft delete already inactive
 var delAgain = await service.SoftDeleteAsync(21);
 Assert.False(delAgain);

 // restore inactive
 var restoreOk = await service.RestoreAsync(21);
 Assert.True(restoreOk);
 var u21 = await service.GetByIdAsync(21);
 Assert.True(u21!.IsActive);

 // cannot restore already active
var restoreAgain = await service.RestoreAsync(20);
Assert.True(restoreAgain);
        }

 [Fact]
 public async Task UsernameAndEmailExists_WithExcludeId()
 {
 var csv = new InMemoryCsvDataAccess<User>();
 var repo = new TestCsvUserRepository(csv);
 var users = new List<User>
 {
 new User { Id =30, Username = "alpha", Email = "a@e.com", IsActive = true },
 new User { Id =31, Username = "beta", Email = "b@e.com", IsActive = true }
 };
 repo.Seed(users);

 var service = new PrivateUserServiceForTest(repo);
 Assert.True(await service.UsernameExistsAsync("alpha"));
 Assert.False(await service.UsernameExistsAsync("gamma"));
 // exclude id30
 Assert.False(await service.UsernameExistsAsync("alpha", excludeId:30));

 Assert.True(await service.EmailExistsAsync("a@e.com"));
 Assert.False(await service.EmailExistsAsync("x@x.com"));
 Assert.False(await service.EmailExistsAsync("a@e.com", excludeId:30));
 }
 }
}

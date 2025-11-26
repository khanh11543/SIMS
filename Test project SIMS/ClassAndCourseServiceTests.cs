using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using SIMS.Models;
using SIMS.Repositories;
using SIMS.Services;
using Xunit;

namespace Test_project_SIMS
{
 public class ClassAndCourseServiceTests
 {
 // Helper to create repository and set _data via reflection
 private TRepo CreateRepoWithData<TRepo, TItem>(List<TItem> data)
 where TRepo : CsvRepository<TItem>
 where TItem : class
 {
 var ctor = typeof(TRepo).GetConstructors(BindingFlags.Public | BindingFlags.Instance).FirstOrDefault();
 // instantiate with dummy csv access and empty configuration
 var repo = (TRepo)Activator.CreateInstance(typeof(TRepo), new object[] { new DummyCsvAccess<TItem>(), new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build() })!;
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
 public async Task ClassService_CreateUpdateIncrementDecrement_Delete_Works()
 {
 var classes = new List<Class>();
 var repo = CreateRepoWithData<ClassRepository, Class>(classes);
 var service = new ClassService(repo);

 var cls = new Class { CourseId =1, LecturerId =2, ClassCode = "C101", MaxStudents =2, IsActive = true };
 var createdOk = await service.CreateAsync(cls);
 Assert.True(createdOk);
 Assert.Equal(1, cls.Id);
 Assert.Equal(0, cls.CurrentStudents);

 // increment
 var inc1 = await service.IncrementStudentCount(1);
 Assert.True(inc1);
 var c = await service.GetByIdAsync(1);
 Assert.Equal(1, c!.CurrentStudents);

 var inc2 = await service.IncrementStudentCount(1);
 Assert.True(inc2);
 c = await service.GetByIdAsync(1);
 Assert.Equal(2, c!.CurrentStudents);

 // cannot increment beyond max
 var inc3 = await service.IncrementStudentCount(1);
 Assert.False(inc3);

 // decrement
 var dec1 = await service.DecrementStudentCount(1);
 Assert.True(dec1);
 c = await service.GetByIdAsync(1);
 Assert.Equal(1, c!.CurrentStudents);

 var dec2 = await service.DecrementStudentCount(1);
 Assert.True(dec2);
 c = await service.GetByIdAsync(1);
 Assert.Equal(0, c!.CurrentStudents);

 // cannot decrement below zero
 var dec3 = await service.DecrementStudentCount(1);
 Assert.False(dec3);

 // delete
 var del = await service.DeleteAsync(1);
 Assert.True(del);
 var after = await service.GetAllAsync();
 Assert.Empty(after);
 }

 [Fact]
 public async Task ClassService_HasAvailableSlots_RespectsIsActiveAndCounts()
 {
 var classes = new List<Class>
 {
 new Class { Id =1, CourseId=1, LecturerId=1, ClassCode = "A", MaxStudents =10, CurrentStudents =5, IsActive = true },
 new Class { Id =2, CourseId=1, LecturerId=1, ClassCode = "B", MaxStudents =5, CurrentStudents =5, IsActive = true },
 new Class { Id =3, CourseId=1, LecturerId=1, ClassCode = "C", MaxStudents =5, CurrentStudents =0, IsActive = false }
 };
 var repo = CreateRepoWithData<ClassRepository, Class>(classes);
 var service = new ClassService(repo);

 Assert.True(await service.HasAvailableSlots(1));
 Assert.False(await service.HasAvailableSlots(2));
 Assert.False(await service.HasAvailableSlots(3));
 }

 [Fact]
 public async Task CourseService_CreateUpdateDeleteAndExists_Works()
 {
 var courses = new List<Course>();
 var repo = CreateRepoWithData<CourseRepository, Course>(courses);
 var service = new CourseService(repo);

 var course = new Course { CourseCode = "CS101", CourseName = "Intro", Credits =3, FacultyId =1, IsActive = true };
 var created = await service.CreateCourseAsync(course);
 Assert.Equal(1, created.Id);

 // duplicate code should throw
 var dup = new Course { CourseCode = "CS101", CourseName = "Dup", Credits =3 };
 await Assert.ThrowsAsync<InvalidOperationException>(async () => await service.CreateCourseAsync(dup));

 // update existing
 created.CourseName = "Intro Updated";
 var updated = await service.UpdateCourseAsync(created);
 Assert.Equal("Intro Updated", updated.CourseName);

 // check exists
 Assert.True(await service.CourseCodeExistsAsync("CS101"));
 Assert.False(await service.CourseCodeExistsAsync("NOPE"));

 // delete
 var del = await service.DeleteCourseAsync(1);
 Assert.True(del);
 // after delete, course IsActive should be false
 var c = await service.GetCourseByIdAsync(1);
 Assert.False(c!.IsActive);
 }
 }
}

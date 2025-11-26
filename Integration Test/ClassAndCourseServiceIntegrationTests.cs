using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SIMS.Models;
using SIMS.Repositories;
using SIMS.Services;
using Xunit;

namespace Integration_Test
{
 public class ClassAndCourseServiceIntegrationTests
 {
 private ClassRepository CreateInMemoryClassRepository(List<Class> initialData)
 {
 var repo = new ClassRepository(new DummyCsvAccess<Class>(), new ConfigurationBuilder().Build());
 var field = typeof(SIMS.Repositories.CsvRepository<Class>).GetField("_data", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy);
 field!.SetValue(repo, initialData);
 return repo;
 }

 private CourseRepository CreateInMemoryCourseRepository(List<Course> initialData)
 {
 var repo = new CourseRepository(new DummyCsvAccess<Course>(), new ConfigurationBuilder().Build());
 var field = typeof(SIMS.Repositories.CsvRepository<Course>).GetField("_data", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.FlattenHierarchy);
 field!.SetValue(repo, initialData);
 return repo;
 }

 private class DummyCsvAccess<T> : SIMS.Interfaces.ICsvDataAccess<T> where T : class
 {
 public Task<List<T>> ReadAsync(string filePath) => Task.FromResult(new List<T>());
 public Task WriteAsync(string filePath, List<T> data) => Task.CompletedTask;
 }

 private static Class MakeClass(int id, int courseId, int? lecturerId, int maxStudents =30, int current =0, bool isActive = true, string code = "C1")
 => new Class
 {
 Id = id,
 ClassCode = code + id,
 ClassName = $"Class {id}",
 CourseId = courseId,
 LecturerId = lecturerId,
 MaxStudents = maxStudents,
 CurrentStudents = current,
 IsActive = isActive
 };

 private static Course MakeCourse(int id, string code, bool isActive = true)
 => new Course
 {
 Id = id,
 CourseCode = code,
 CourseName = $"Course {code}",
 IsActive = isActive
 };

 [Fact]
 public async Task ClassService_GettersAndFilters_ReturnExpectedResults()
 {
 var seed = new List<Class>
 {
 MakeClass(1,100,10, maxStudents:20, current:5, isActive:true, code:"CLS"),
 MakeClass(2,100,11, maxStudents:20, current:20, isActive:true, code:"CLS"),
 MakeClass(3,101,10, maxStudents:25, current:0, isActive:false, code:"CLS")
 };

 var repo = CreateInMemoryClassRepository(seed);
 var svc = new ClassService(repo);

 var all = (await svc.GetAllAsync()).ToList();
 Assert.Equal(3, all.Count);

 var byId = await svc.GetByIdAsync(1);
 Assert.NotNull(byId);
 Assert.Equal(100, byId!.CourseId);

 var byCode = await svc.GetByCodeAsync(seed[0].ClassCode);
 Assert.NotNull(byCode);
 Assert.Equal(seed[0].ClassName, byCode!.ClassName);

 var byCourse = (await svc.GetByCourseAsync(100)).ToList();
 Assert.Equal(2, byCourse.Count);
 Assert.All(byCourse, c => Assert.Equal(100, c.CourseId));

 var byLecturer10 = (await svc.GetByLecturerAsync(10)).ToList();
 // Only active classes are returned by repository methods
 Assert.Single(byLecturer10);
 Assert.Equal(10, byLecturer10[0].LecturerId);

 var available = (await svc.GetAvailableClassesAsync()).ToList();
 // class1 has slots, class2 is full, class3 inactive
 Assert.Single(available);
 Assert.Equal(1, available[0].Id);
 }

 [Fact]
 public async Task ClassService_CreateUpdateDelete_AndSlotManagement_Works()
 {
 var seed = new List<Class>();
 var repo = CreateInMemoryClassRepository(seed);
 var svc = new ClassService(repo);

 var newClass = new Class
 {
 ClassCode = "NEW100",
 ClassName = "New Class",
 CourseId =200,
 MaxStudents =2,
 IsActive = true
 };

 var createdOk = await svc.CreateAsync(newClass);
 Assert.True(createdOk);

 // repository should now contain the new class with Id =1
 var all = (await svc.GetAllAsync()).ToList();
 Assert.Single(all);
 var created = all[0];
 Assert.Equal(1, created.Id);
 Assert.Equal(0, created.CurrentStudents);

 // Update
 created.ClassName = "Updated Name";
 var updateOk = await svc.UpdateAsync(created);
 Assert.True(updateOk);
 var fetched = await svc.GetByIdAsync(created.Id);
 Assert.Equal("Updated Name", fetched!.ClassName);

 // HasAvailableSlots true initially
 Assert.True(await svc.HasAvailableSlots(created.Id));

 // Increment twice -> reaches max then further increment fails
 Assert.True(await svc.IncrementStudentCount(created.Id));
 Assert.True(await svc.IncrementStudentCount(created.Id));
 Assert.False(await svc.IncrementStudentCount(created.Id));

 // Decrement
 Assert.True(await svc.DecrementStudentCount(created.Id));
 Assert.True((await svc.GetByIdAsync(created.Id))!.CurrentStudents < (await svc.GetByIdAsync(created.Id))!.MaxStudents);

 // Delete
 var delOk = await svc.DeleteAsync(created.Id);
 Assert.True(delOk);
 var shouldBeNull = await svc.GetByIdAsync(created.Id);
 Assert.Null(shouldBeNull);
 }

 [Fact]
 public async Task CourseService_CRUD_AndChecks_Works()
 {
 var seed = new List<Course>
 {
 MakeCourse(1, "CS101", isActive:true),
 MakeCourse(2, "CS102", isActive:false)
 };

 var repo = CreateInMemoryCourseRepository(seed);
 var svc = new CourseService(repo);

 var all = (await svc.GetAllCoursesAsync()).ToList();
 // GetAllCoursesAsync returns only active
 Assert.Single(all);
 Assert.Equal("CS101", all[0].CourseCode);

 var byId = await svc.GetCourseByIdAsync(1);
 Assert.NotNull(byId);

 var byCode = await svc.GetCourseByCodeAsync("CS101");
 Assert.NotNull(byCode);

 // Create new course with unique code
 var newCourse = new Course { CourseCode = "CS103", CourseName = "New Course" };
 var created = await svc.CreateCourseAsync(newCourse);
 Assert.Equal(3, created.Id);
 Assert.Equal("CS103", created.CourseCode);

 // Creating duplicate code should throw
 await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CreateCourseAsync(new Course { CourseCode = "CS101", CourseName = "Dup" }));

 // Update existing
 created.CourseName = "Updated Course";
 var updated = await svc.UpdateCourseAsync(created);
 Assert.Equal("Updated Course", updated.CourseName);

 // Update non-existing should throw
 await Assert.ThrowsAsync<InvalidOperationException>(() => svc.UpdateCourseAsync(new Course { Id =999, CourseCode = "X", CourseName = "No" }));

 // Delete sets IsActive = false
 var delOk = await svc.DeleteCourseAsync(created.Id);
 Assert.True(delOk);
 var after = await svc.GetCourseByIdAsync(created.Id);
 Assert.False(after!.IsActive);

 // CourseCodeExistsAsync
 Assert.True(await svc.CourseCodeExistsAsync("CS101"));
 Assert.False(await svc.CourseCodeExistsAsync("NONEXIST"));

 // GetAvailableCoursesAsync returns only active
 var available = (await svc.GetAvailableCoursesAsync()).ToList();
 Assert.Single(available);
 Assert.Equal("CS101", available[0].CourseCode);
 }
 }
}

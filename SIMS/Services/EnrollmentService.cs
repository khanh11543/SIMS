using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Models.Enums;
using SIMS.Repositories;

namespace SIMS.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly EnrollmentRepository _enrollmentRepository;
        private readonly CourseRepository _courseRepository;
        private readonly ClassRepository _classRepository;

        public EnrollmentService(EnrollmentRepository enrollmentRepository, CourseRepository courseRepository, ClassRepository classRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
            _classRepository = classRepository;
        }

        public async Task<IEnumerable<Enrollment>> GetAllEnrollmentsAsync()
        {
            return await _enrollmentRepository.GetAllAsync();
        }

        public async Task<Enrollment?> GetEnrollmentByIdAsync(int id)
        {
            return await _enrollmentRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentIdAsync(int studentId)
        {
            return await _enrollmentRepository.GetByStudentIdAsync(studentId);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseIdAsync(int courseId)
        {
            return await _enrollmentRepository.GetByCourseIdAsync(courseId);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByClassIdAsync(int classId)
        {
            var allEnrollments = await _enrollmentRepository.GetAllAsync();
            return allEnrollments.Where(e => e.ClassId == classId);
        }

        public async Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment)
        {
            if (await IsStudentEnrolledAsync(enrollment.StudentId, enrollment.CourseId))
            {
                throw new InvalidOperationException("Student is already enrolled in this course.");
            }

            var course = await _courseRepository.GetByIdAsync(enrollment.CourseId);
            if (course == null)
            {
                throw new InvalidOperationException("Course not found.");
            }

            // Check if class exists and has available slots
            var @class = await _classRepository.GetByIdAsync(enrollment.ClassId);
            if (@class == null)
            {
                throw new InvalidOperationException("Class not found.");
            }

            if (@class.CurrentStudents >= @class.MaxStudents)
            {
                throw new InvalidOperationException($"Class {@class.ClassName} is full. Maximum students: {@class.MaxStudents}");
            }

            if (!@class.IsActive)
            {
                throw new InvalidOperationException("Class is not active.");
            }

            enrollment.Id = await _enrollmentRepository.GetNextIdAsync();
            enrollment.EnrollmentDate = DateTime.Now;
            enrollment.Status = EnrollmentStatus.Active;

            // Increment class student count
            @class.CurrentStudents++;
            await _classRepository.UpdateAsync(@class);

            return await _enrollmentRepository.AddAsync(enrollment);
        }

        public async Task<Enrollment> UpdateEnrollmentAsync(Enrollment enrollment)
        {
            var existing = await _enrollmentRepository.GetByIdAsync(enrollment.Id);
            if (existing == null)
            {
                throw new InvalidOperationException($"Enrollment with ID {enrollment.Id} not found.");
            }

            return await _enrollmentRepository.UpdateAsync(enrollment);
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null) return false;

            // Decrement class student count
            var @class = await _classRepository.GetByIdAsync(enrollment.ClassId);
            if (@class != null && @class.CurrentStudents > 0)
            {
                @class.CurrentStudents--;
                await _classRepository.UpdateAsync(@class);
            }

            return await _enrollmentRepository.DeleteAsync(id);
        }

        public async Task<bool> IsStudentEnrolledAsync(int studentId, int courseId)
        {
            var enrollments = await _enrollmentRepository.GetByStudentIdAsync(studentId);
            return enrollments.Any(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active);
        }
    }
}

using SIMS.Helpers;
using SIMS.Interfaces;
using SIMS.Models;
using SIMS.Repositories;
using SIMS.Services;


namespace SIMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddRazorPages();

            // Configure Session
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add HttpContextAccessor for accessing HttpContext in views
            builder.Services.AddHttpContextAccessor();

            // Register CSV Data Access
            builder.Services.AddSingleton(typeof(ICsvDataAccess<>), typeof(CsvDataAccess<>));

            // Register Repositories
            builder.Services.AddSingleton<StudentRepository>();
            builder.Services.AddSingleton<CourseRepository>();
            builder.Services.AddSingleton<EnrollmentRepository>();
            builder.Services.AddSingleton<UserRepository>();
            builder.Services.AddSingleton<FacultyRepository>();
            builder.Services.AddSingleton<LecturerRepository>();
            builder.Services.AddSingleton<RoomRepository>();
            builder.Services.AddSingleton<ScheduleRepository>();
            builder.Services.AddSingleton<ClassRepository>();
            builder.Services.AddSingleton<AttendanceRepository>();
            builder.Services.AddSingleton<GradeRepository>();

            // Register Services
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IFacultyService, FacultyService>();
            builder.Services.AddScoped<ILecturerService, LecturerService>();
            builder.Services.AddScoped<IRoomService, RoomService>();
            builder.Services.AddScoped<IScheduleService, ScheduleService>();
            builder.Services.AddScoped<IClassService, ClassService>();
            builder.Services.AddScoped<IAttendanceService, AttendanceService>();
            builder.Services.AddScoped<IGradeService, GradeService>();
            builder.Services.AddScoped<IUserService, UserService>();

            // Register generic repository for Attendance
            builder.Services.AddScoped<IRepository<Attendance>>(provider =>
                provider.GetRequiredService<AttendanceRepository>());

            // Register generic repository for Grade
            builder.Services.AddScoped<IRepository<Grade>>(provider =>
                provider.GetRequiredService<GradeRepository>());

            // Configure Data Path
            builder.Configuration["DataPath"] = Path.Combine(Directory.GetCurrentDirectory(), "Data");

            var app = builder.Build();


            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();
            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
            
    }

    }
}
        

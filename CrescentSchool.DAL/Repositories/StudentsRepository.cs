using CrescentSchool.Core.Extensions;
using CrescentSchool.DAL.DbContext;
using CrescentSchool.DAL.Dtos;
using CrescentSchool.DAL.Entities;
using CrescentSchool.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CrescentSchool.DAL.Repositories;

public class StudentsRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : IStudentsRepository
{
    public async Task<List<Student>> GetStudentsByIdsAsync(List<Guid> studentIds, CancellationToken cancellation, bool includeInactive)
    {
        IQueryable<Student> query = context.Students
            .Include(s => s.Instructor)
            .ThenInclude(i => i.User)
            .Include(s => s.User)
            .Include(s => s.WeeklyAppointments);
        
        if (!includeInactive)
            query = query.Where(s => s.Status == StudentStatus.Active);

        if (studentIds.Count == 0)
            return await query.ToListAsync(cancellation);

        return await query.Where(s => studentIds.Contains(s.Id)).ToListAsync(cancellation);
    }
    public async Task<List<Student>> GetStudentsByParentIdAsync(Guid parentId, CancellationToken cancellationToken)
    {
        return await context.Students
            .Where(s => s.ParentId == parentId)
            .Include(s => s.User)
            .Include(s => s.WeeklyAppointments)
            .ToListAsync(cancellationToken);
    }
    public async Task<Student?> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Students
            .Include(s => s.Instructor)
                .ThenInclude(i => i.User)
            .Include(s => s.WeeklyAppointments)
            .Include(s => s.User)
            .Include(s => s.StudentMonthlyReports)
            .FirstOrDefaultAsync(s => s.Id == id && s.User.IsActive, cancellationToken);
    }
    public async Task AddMonthlyReport(Guid studentId, CreateMonthlyReportDto studentMonthlyReportDto)
    {
        var student = await context.Students
            .Where(s => s.Id == studentId && s.User.IsActive)
            .Include(s => s.StudentMonthlyReports)
                .ThenInclude(r => r.IslamicStudiesBooks)
            .Include(s => s.StudentMonthlyReports)
                .ThenInclude(r => r.TajweedRules)
            .Include(s => s.StudentMonthlyReports)
                .ThenInclude(r => r.BasicQuranRecitationRules)
            .Include(s => s.Sessions)
            .FirstOrDefaultAsync();

        if (student is null)
            throw new NotFoundException("Student", studentId);

        var monthlyReport = new StudentMonthlyReport
        {
            Date = DateTime.SpecifyKind(studentMonthlyReportDto.Date,
                                        DateTimeKind.Utc),
            Memorization = studentMonthlyReportDto.Memorization,
            Reading = studentMonthlyReportDto.Reading,
            NoOfMemorizationAyah = studentMonthlyReportDto.NoOfMemorizationAyah,
            MemorizationGrade = studentMonthlyReportDto.MemorizationGrade,
            ReadingGrade = studentMonthlyReportDto.ReadingGrade,
            NoOfReadingAyah = studentMonthlyReportDto.NoOfReadingAyah,
            BasicQuranRecitationRulesProgress = studentMonthlyReportDto.BasicQuranRecitationRulesProgress,
            BasicQuranRecitationRules = studentMonthlyReportDto.BasicQuranRecitationRules,
            TajweedRules = studentMonthlyReportDto.TajweedRules,
            TajweedRulesProgress = studentMonthlyReportDto.TajweedRulesProgress,
            QuranComments = studentMonthlyReportDto.QuranComments,
            IslamicStudiesComments = studentMonthlyReportDto.IslamicStudiesComments,
            IslamicStudiesTopics = studentMonthlyReportDto.IslamicStudiesTopics,
            IslamicStudiesBooks = studentMonthlyReportDto.IslamicStudiesBooks,
            IslamicStudiesProgress = studentMonthlyReportDto.IslamicStudiesProgress,
            OthersIslamicStudiesBooks = studentMonthlyReportDto.OthersIslamicStudiesBooks
        };
        student.StudentMonthlyReports.Add(monthlyReport);
        await context.SaveChangesAsync();
    }
    public async Task<List<StudentMonthlyReport>> GetMonthlyReports(Guid id, CancellationToken cancellation)
        => await context.StudentMonthlyReports
            .Where(r => r.Student.Id == id)
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .Include(r => r.Student)
                .ThenInclude(s => s.Instructor)
                    .ThenInclude(i => i!.User)
            .ToListAsync(cancellation);
    public async Task<StudentMonthlyReport?> GetCurrentMonthReport(Guid studentId, CancellationToken cancellationToken)
    {
        var nowUtc = DateTime.UtcNow;

        var monthStart = new DateTime(
            nowUtc.Year,
            nowUtc.Month,
            1,
            0, 0, 0,
            DateTimeKind.Utc);

        var monthEnd = monthStart.AddMonths(1);

        return await context.StudentMonthlyReports
            .Where(r =>
                r.Student.Id == studentId &&
                r.Student.Status == StudentStatus.Active &&
                r.Date >= monthStart &&
                r.Date < monthEnd)
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .Include(r => r.Student)
                .ThenInclude(s => s.Instructor)
                    .ThenInclude(i => i!.User)
            .Include(r => r.IslamicStudiesBooks)
            .Include(r => r.TajweedRules)
            .Include(r => r.BasicQuranRecitationRules)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<List<StudentMonthlyReport>> GetCurrentMonthReports(CancellationToken cancellationToken)
    {
        var nowUtc = DateTime.UtcNow;

        var monthStart = new DateTime(
            nowUtc.Year,
            nowUtc.Month,
            1,
            0, 0, 0,
            DateTimeKind.Utc);

        var monthEnd = monthStart.AddMonths(1);

        return await context.StudentMonthlyReports
            .AsNoTracking()
            .Where(r =>
                r.Student.Status == StudentStatus.Active &&
                r.Date >= monthStart &&
                r.Date < monthEnd)
            .Include(r => r.Student)
                .ThenInclude(s => s.User)
            .Include(r => r.Student)
                .ThenInclude(s => s.Instructor)
                    .ThenInclude(i => i!.User)
            .Include(r => r.IslamicStudiesBooks)
            .Include(r => r.TajweedRules)
            .Include(r => r.BasicQuranRecitationRules)
            .ToListAsync(cancellationToken);
    }
    public async Task DeactivateStudent(Guid id, CancellationToken cancellationToken)
    {
        var student = await context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException("Student", id);
        student.Status = StudentStatus.InActive;
        await context.SaveChangesAsync(cancellationToken);
    }
    public async Task ActivateStudent(Guid id, CancellationToken cancellationToken)
    {
        var student = await context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException("Student", id);
        student.Status = StudentStatus.Active;
        await context.SaveChangesAsync(cancellationToken);
    }
    public async Task UpdateStudentAsync(Student student, CancellationToken cancellationToken)
    {
        context.Update(student);
        await context.SaveChangesAsync(cancellationToken);
    }
    public async Task<Guid> CreateStudentAsync(CreateStudentDto dto, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName ?? GenerateRandomString(),
                Country = dto.Country,
                PhoneNumber = dto.PhoneNumber,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(user, nameof(Role.Student));

            var student = new Student(new Guid(user.Id), dto.InstructorId, dto.Fees,
                [.. dto.WeeklyAppointments.Select(w =>
                    new WeeklyAppointment
                    {
                        Day = w.Day,
                        Time = w.Time,
                        Duration = w.Duration,
                        TimeZone = w.TimeZone,
                    })],
                dto.ZoomLink,
                user);

            context.Students.Add(student);

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return student.Id;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
    private static string GenerateRandomString(int length = 5)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string([.. Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)])]);
    }
}

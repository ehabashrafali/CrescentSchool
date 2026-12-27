using CrescentSchool.DAL.Dtos;
using CrescentSchool.DAL.Entities;

namespace CrescentSchool.DAL.Repositories;

public interface IStudentsRepository
{
    public Task<List<Student>> GetStudentsByIdsAsync(List<Guid> studentIds, CancellationToken cancellation = default, bool includeInactive = true);
    public Task<Student?> GetStudentByIdAsync(Guid studentId, CancellationToken cancellationToken = default);
    public Task AddMonthlyReport(Guid studentId, CreateMonthlyReportDto studentMonthlyReportDto);
    Task<List<StudentMonthlyReport>> GetMonthlyReports(Guid id, CancellationToken cancellation);
    Task<StudentMonthlyReport?> GetCurrentMonthReport(Guid id, CancellationToken cancellationToken);
    Task<List<StudentMonthlyReport>> GetCurrentMonthReports(CancellationToken cancellationToken);
    Task DeactivateStudent(Guid id, CancellationToken cancellationToken);
    Task ActivateStudent(Guid id, CancellationToken cancellationToken);
    Task UpdateStudentAsync(Student student, CancellationToken cancellationToken);
    Task<Guid> CreateStudentAsync(CreateStudentDto createStudentDto, CancellationToken cancellationToken);
    Task<List<Student>> GetStudentsByParentIdAsync(Guid parentId, CancellationToken cancellationToken);
}

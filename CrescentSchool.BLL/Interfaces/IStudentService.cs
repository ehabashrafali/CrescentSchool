using CrescentSchool.BLL.DTOs;
using CrescentSchool.DAL.Dtos;

namespace CrescentSchool.BLL.Interfaces;

public interface IStudentService
{
    Task<StudentDto?> GetStudentByIdAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<List<StudentDto>> GetStudentsAsync(List<Guid> studentIds, CancellationToken cancellationToken = default);
    Task AddMonthlyReport(Guid studentId, CreateMonthlyReportDto studentMonthlyReportDto);
    Task<List<MonthlyReportViewDto>> GetMonthlyReportsAsync(Guid id, CancellationToken cancellation = default);
    Task<MonthlyReportViewDto?> GetCurrentMonthReport(Guid id, CancellationToken cancellationToken);
    Task<List<MonthlyReportViewDto>> GetCurrentMonthReports(CancellationToken cancellationToken);
    Task DeactivateStudentAsync(Guid id, CancellationToken cancellationToken);
    Task ActivateStudentAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> UpdateStudentAsync(Guid id, UpdateStudentDto updateStudentDto, CancellationToken cancellationToken);
    Task<Guid> CreateStudentAsync(CreateStudentDto createStudentDto, CancellationToken cancellationToken);
    Task DeleteStudentAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> UpdateReportAsync(MonthlyReportViewDto monthlyReportDto, CancellationToken cancellationToken);
    Task<List<StudentDto>> GetStudentsByParentIdAsync(Guid parentId, CancellationToken cancellationToken);
}

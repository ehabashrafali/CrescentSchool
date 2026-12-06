using CrescentSchool.BLL.DTOs;
using CrescentSchool.DAL.Dtos;

namespace CrescentSchool.BLL.Interfaces;

public interface IParentService
{
    Task<ParentDto> GetParentByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> UpdateParentAsync(Guid id, UpdateParentDto updateParentDto, CancellationToken cancellationToken);
    Task DeleteParentAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateParentAsync(CreateParentDto createParentDto, CancellationToken cancellationToken);
    Task<List<ParentDto>> GetParentsAsync(CancellationToken cancellationToken);
}

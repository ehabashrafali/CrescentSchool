using CrescentSchool.BLL.DTOs;
using CrescentSchool.BLL.Interfaces;
using CrescentSchool.BLL.Mappings;
using CrescentSchool.DAL.Dtos;
using CrescentSchool.DAL.Repositories;

namespace CrescentSchool.BLL.Services;

public class ParentService(IParentsRepository parentsRepository) : IParentService
{
    public async Task<ParentDto> GetParentByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var parent = await parentsRepository.GetParentByIdAsync(id, cancellationToken);
        return parent.ToParentDto();
    }

    public Task<Guid> UpdateParentAsync(Guid id, UpdateParentDto updateParentDto, CancellationToken cancellationToken)
        => parentsRepository.UpdateParentAsync(id, updateParentDto, cancellationToken);

    public Task DeleteParentAsync(Guid id, CancellationToken cancellationToken)
        => parentsRepository.DeleteParentAsync(id, cancellationToken);

    public Task<Guid> CreateParentAsync(CreateParentDto createParentDto, CancellationToken cancellationToken)
        => parentsRepository.CreateParentAsync(createParentDto, cancellationToken);

    public async Task<List<ParentDto>> GetParentsAsync(CancellationToken cancellationToken)
    {
        var parents = await parentsRepository.GetParentsAsync(cancellationToken);
        return [.. parents.Select(p => p.ToParentDto())];
    }
}

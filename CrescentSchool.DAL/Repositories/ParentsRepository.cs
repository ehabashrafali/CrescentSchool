using CrescentSchool.Core.Extensions;
using CrescentSchool.DAL.DbContext;
using CrescentSchool.DAL.Dtos;
using CrescentSchool.DAL.Entities;
using CrescentSchool.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CrescentSchool.DAL.Repositories;

public interface IParentsRepository
{
    Task<Parent> GetParentByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> UpdateParentAsync(Guid id, UpdateParentDto dto, CancellationToken cancellationToken);
    Task DeleteParentAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateParentAsync(CreateParentDto dto, CancellationToken cancellationToken);
    Task<List<Parent>> GetParentsAsync(CancellationToken cancellationToken);
}

public class ParentsRepository(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager
) : IParentsRepository
{
    public async Task<Parent> GetParentByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context
            .Parents.Include(p => p.User)
            .Include(p => p.Students)
                .ThenInclude(s => s.User)
            .Include(p => p.Students)
                .ThenInclude(s => s.WeeklyAppointments)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Parent", id);
    }

    public async Task<Guid> UpdateParentAsync(
        Guid id,
        UpdateParentDto dto,
        CancellationToken cancellationToken
    )
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var parent = await context
            .Parents.Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Parent", id);

        var students = await context
            .Students.Where(s => dto.StudentIds.Contains(s.Id))
            .ToListAsync(cancellationToken);

        if (students.Count != dto.StudentIds.Distinct().Count())
            throw new InvalidOperationException("One or more students were not found");

        var currentStudents = await context
            .Students.IgnoreQueryFilters()
            .Where(s => s.ParentId == id)
            .ToListAsync(cancellationToken);

        parent.User.FirstName = dto.FirstName;
        parent.User.LastName = dto.LastName;
        parent.User.Email = dto.Email;
        parent.User.UserName = dto.Email;
        parent.User.PhoneNumber = dto.PhoneNumber;

        var result = await userManager.UpdateAsync(parent.User);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description))
            );

        parent.Email = dto.Email;
        foreach (var student in currentStudents)
            student.ParentId = null;
        foreach (var student in students)
            student.ParentId = parent.Id;

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return parent.Id;
    }

    public async Task DeleteParentAsync(Guid id, CancellationToken cancellationToken)
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var parent = await context
            .Parents.IgnoreQueryFilters()
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new NotFoundException("Parent", id);

        var students = await context
            .Students.IgnoreQueryFilters()
            .Where(s => s.ParentId == id)
            .ToListAsync(cancellationToken);

        foreach (var student in students)
            student.ParentId = null;

        context.Parents.Remove(parent);
        await context.SaveChangesAsync(cancellationToken);

        var result = await userManager.DeleteAsync(parent.User);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description))
            );

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<Guid> CreateParentAsync(
        CreateParentDto dto,
        CancellationToken cancellationToken
    )
    {
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var students = await context
            .Students.Where(s => dto.StudentIds.Contains(s.Id))
            .ToListAsync(cancellationToken);

        if (students.Count != dto.StudentIds.Distinct().Count())
            throw new InvalidOperationException("One or more students were not found");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            EmailConfirmed = true,
            IsActive = true,
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(user, nameof(Role.Parent));

        var parent = new Parent
        {
            Id = Guid.Parse(user.Id),
            Email = dto.Email,
            User = user,
            Students = students,
        };
        context.Parents.Add(parent);

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return parent.Id;
    }

    public async Task<List<Parent>> GetParentsAsync(CancellationToken cancellationToken)
    {
        return await context
            .Parents.Include(p => p.User)
            .Include(p => p.Students)
                .ThenInclude(s => s.User)
            .Include(p => p.Students)
                .ThenInclude(s => s.WeeklyAppointments)
            .ToListAsync(cancellationToken);
    }
}

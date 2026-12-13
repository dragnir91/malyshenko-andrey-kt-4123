using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Services;

public interface IGroupService
{
    Task<GroupDto[]> GetGroupsAsync(GroupFilter filter, CancellationToken ct);
    Task<ServiceResult<GroupDto>> CreateAsync(GroupInput input, CancellationToken ct);
    Task<ServiceResult<GroupDto>> UpdateAsync(int id, GroupInput input, CancellationToken ct);
    Task<ServiceResult<GroupDto>> DeleteAsync(int id, CancellationToken ct);
}

public class GroupService(StudentDbContext db) : IGroupService
{
    public async Task<GroupDto[]> GetGroupsAsync(GroupFilter filter, CancellationToken ct)
    {
        var query = db.Groups.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Specialty))
            query = query.Where(x => x.Specialty == filter.Specialty);
        if (filter.AdmissionYear is int year) query = query.Where(x => x.AdmissionYear == year);
        if (filter.IsDeleted is bool deleted) query = query.Where(x => x.IsDeleted == deleted);
        return await query.OrderBy(x => x.Id).Select(x =>
            new GroupDto(x.Id, x.GroupName, x.Specialty, x.AdmissionYear, x.IsDeleted)).ToArrayAsync(ct);
    }

    public async Task<ServiceResult<GroupDto>> CreateAsync(GroupInput input, CancellationToken ct)
    {
        var entity = new Group();
        var error = await ValidateAsync(input, null, ct);
        if (error is not null) return error;
        Apply(entity, input);
        db.Groups.Add(entity);
        await db.SaveChangesAsync(ct);
        return ServiceResult<GroupDto>.Success(ToDto(entity), 201);
    }

    public async Task<ServiceResult<GroupDto>> UpdateAsync(int id, GroupInput input, CancellationToken ct)
    {
        var entity = await db.Groups.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        if (entity is null) return ServiceResult<GroupDto>.Failure(404, "Group not found.");
        var error = await ValidateAsync(input, id, ct);
        if (error is not null) return error;
        Apply(entity, input);
        await db.SaveChangesAsync(ct);
        return ServiceResult<GroupDto>.Success(ToDto(entity));
    }

    public async Task<ServiceResult<GroupDto>> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Groups.Include(x => x.Students).SingleOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return ServiceResult<GroupDto>.Failure(404, "Group not found.");
        entity.IsDeleted = true;
        foreach (var student in entity.Students) student.IsDeleted = true;
        await db.SaveChangesAsync(ct);
        return ServiceResult<GroupDto>.Success(ToDto(entity));
    }

    private async Task<ServiceResult<GroupDto>?> ValidateAsync(GroupInput input, int? id, CancellationToken ct)
    {
        if (!GroupNameValidator.IsValid(input.GroupName) || string.IsNullOrWhiteSpace(input.Specialty)
            || input.Specialty.Length > 120 || input.AdmissionYear is < 1900 or > 2200)
            return ServiceResult<GroupDto>.Failure(400, "Invalid group data.");
        if (await db.Groups.AnyAsync(x => x.GroupName == input.GroupName && (!id.HasValue || x.Id != id.Value), ct))
            return ServiceResult<GroupDto>.Failure(409, "Group name already exists.");
        return null;
    }

    private static void Apply(Group entity, GroupInput input)
    {
        entity.GroupName = input.GroupName;
        entity.Specialty = input.Specialty.Trim();
        entity.AdmissionYear = input.AdmissionYear;
    }

    private static GroupDto ToDto(Group x) => new(x.Id, x.GroupName, x.Specialty, x.AdmissionYear, x.IsDeleted);
}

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
        if (filter.SpecialityId is int speciality) query = query.Where(x => x.SpecialityId == speciality);
        if (filter.Course is int course) query = query.Where(x => x.Course == course);
        if (!string.IsNullOrWhiteSpace(filter.Name)) query = query.Where(x => x.Name == filter.Name);
        if (filter.IsDeleted is bool deleted) query = query.Where(x => x.IsDeleted == deleted);
        return await query.OrderBy(x => x.GroupId).Select(x =>
            new GroupDto(x.GroupId, x.Name, x.Course, x.SpecialityId, x.IsDeleted)).ToArrayAsync(ct);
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
        var entity = await db.Groups.SingleOrDefaultAsync(x => x.GroupId == id && !x.IsDeleted, ct);
        if (entity is null) return ServiceResult<GroupDto>.Failure(404, "Group not found.");
        var error = await ValidateAsync(input, id, ct);
        if (error is not null) return error;
        Apply(entity, input);
        await db.SaveChangesAsync(ct);
        return ServiceResult<GroupDto>.Success(ToDto(entity));
    }

    public async Task<ServiceResult<GroupDto>> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Groups.Include(x => x.Students).SingleOrDefaultAsync(x => x.GroupId == id, ct);
        if (entity is null) return ServiceResult<GroupDto>.Failure(404, "Group not found.");
        entity.IsDeleted = true;
        foreach (var student in entity.Students) student.IsDeleted = true;
        await db.SaveChangesAsync(ct);
        return ServiceResult<GroupDto>.Success(ToDto(entity));
    }

    private async Task<ServiceResult<GroupDto>?> ValidateAsync(GroupInput input, int? id, CancellationToken ct)
    {
        if (!GroupNameValidator.IsValid(input.Name) || input.Course < 1 || !await db.Specialitys.AnyAsync(x => x.SpecialityId == input.SpecialityId, ct))
            return ServiceResult<GroupDto>.Failure(400, "Invalid group data.");
        if (await db.Groups.AnyAsync(x => x.Name == input.Name && (!id.HasValue || x.GroupId != id.Value), ct))
            return ServiceResult<GroupDto>.Failure(409, "Group name already exists.");
        return null;
    }

    private static void Apply(Group entity, GroupInput input)
    {
        entity.Name = input.Name;
        entity.Course = input.Course;
        entity.SpecialityId = input.SpecialityId;
    }

    private static GroupDto ToDto(Group x) => new(x.GroupId, x.Name, x.Course, x.SpecialityId, x.IsDeleted);
}

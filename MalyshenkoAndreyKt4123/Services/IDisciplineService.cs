using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Services;

public interface IDisciplineService
{
    Task<DisciplineDto[]> GetDisciplinesAsync(DisciplineFilter filter, CancellationToken ct);
    Task<ServiceResult<DisciplineDto>> CreateAsync(DisciplineInput input, CancellationToken ct);
    Task<ServiceResult<DisciplineDto>> UpdateAsync(int id, DisciplineInput input, CancellationToken ct);
    Task<ServiceResult<DisciplineDto>> DeleteAsync(int id, CancellationToken ct);
}

public class DisciplineService(StudentDbContext db) : IDisciplineService
{
    public async Task<DisciplineDto[]> GetDisciplinesAsync(DisciplineFilter filter, CancellationToken ct)
    {
        var query = db.Disciplines.AsNoTracking();
        if (filter.Direction is DisciplineDirection direction) query = query.Where(x => x.Direction == direction);
        if (filter.IsDeleted is bool deleted) query = query.Where(x => x.IsDeleted == deleted);
        return await query.OrderBy(x => x.Id).Select(x =>
            new DisciplineDto(x.Id, x.Name, x.Direction, x.IsDeleted)).ToArrayAsync(ct);
    }

    public Task<ServiceResult<DisciplineDto>> CreateAsync(DisciplineInput input, CancellationToken ct) =>
        SaveAsync(new Discipline(), input, true, ct);

    public async Task<ServiceResult<DisciplineDto>> UpdateAsync(int id, DisciplineInput input, CancellationToken ct)
    {
        var entity = await db.Disciplines.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
        return entity is null ? ServiceResult<DisciplineDto>.Failure(404, "Discipline not found.") :
            await SaveAsync(entity, input, false, ct);
    }

    public async Task<ServiceResult<DisciplineDto>> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Disciplines.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return ServiceResult<DisciplineDto>.Failure(404, "Discipline not found.");
        entity.IsDeleted = true;
        await db.SaveChangesAsync(ct);
        return ServiceResult<DisciplineDto>.Success(ToDto(entity));
    }

    private async Task<ServiceResult<DisciplineDto>> SaveAsync(Discipline entity, DisciplineInput input, bool isNew, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > 120 || !Enum.IsDefined(input.Direction))
            return ServiceResult<DisciplineDto>.Failure(400, "Invalid discipline data.");
        var name = input.Name.Trim();
        if (await db.Disciplines.AnyAsync(x => x.Name == name && x.Id != entity.Id, ct))
            return ServiceResult<DisciplineDto>.Failure(409, "Discipline already exists.");
        entity.Name = name;
        entity.Direction = input.Direction;
        if (isNew) db.Disciplines.Add(entity);
        await db.SaveChangesAsync(ct);
        return ServiceResult<DisciplineDto>.Success(ToDto(entity), isNew ? 201 : 200);
    }

    private static DisciplineDto ToDto(Discipline x) => new(x.Id, x.Name, x.Direction, x.IsDeleted);
}

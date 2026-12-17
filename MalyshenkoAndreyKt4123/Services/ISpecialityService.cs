using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Services;

public interface ISpecialityService
{
    Task<SpecialityDto[]> GetAsync(SpecialityFilter filter, CancellationToken ct);
    Task<ServiceResult<SpecialityDto>> CreateAsync(SpecialityInput input, CancellationToken ct);
    Task<ServiceResult<SpecialityDto>> UpdateAsync(int id, SpecialityInput input, CancellationToken ct);
}

public class SpecialityService(StudentDbContext db) : ISpecialityService
{
    public Task<SpecialityDto[]> GetAsync(SpecialityFilter filter, CancellationToken ct)
    {
        var q = db.Specialitys.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Title)) q = q.Where(x => x.Title.Contains(filter.Title));
        if (!string.IsNullOrWhiteSpace(filter.Code)) q = q.Where(x => x.Code == filter.Code);
        return q.OrderBy(x => x.SpecialityId).Select(x => new SpecialityDto(x.SpecialityId, x.Title, x.Code)).ToArrayAsync(ct);
    }

    public Task<ServiceResult<SpecialityDto>> CreateAsync(SpecialityInput input, CancellationToken ct) =>
        SaveAsync(new Speciality(), input, true, ct);

    public async Task<ServiceResult<SpecialityDto>> UpdateAsync(int id, SpecialityInput input, CancellationToken ct)
    {
        var entity = await db.Specialitys.FindAsync(new object[] { id }, ct);
        return entity is null ? ServiceResult<SpecialityDto>.Failure(404, "Speciality not found.")
            : await SaveAsync(entity, input, false, ct);
    }

    private async Task<ServiceResult<SpecialityDto>> SaveAsync(Speciality entity, SpecialityInput input, bool isNew, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Title) || input.Title.Length > 120 ||
            string.IsNullOrWhiteSpace(input.Code) || input.Code.Length > 30)
            return ServiceResult<SpecialityDto>.Failure(400, "Invalid speciality data.");
        var code = input.Code.Trim();
        if (await db.Specialitys.AnyAsync(x => x.Code == code && x.SpecialityId != entity.SpecialityId, ct))
            return ServiceResult<SpecialityDto>.Failure(409, "Speciality code already exists.");
        entity.Title = input.Title.Trim();
        entity.Code = code;
        if (isNew) db.Specialitys.Add(entity);
        await db.SaveChangesAsync(ct);
        return ServiceResult<SpecialityDto>.Success(new(entity.SpecialityId, entity.Title, entity.Code), isNew ? 201 : 200);
    }
}

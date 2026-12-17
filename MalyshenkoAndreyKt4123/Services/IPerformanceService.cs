using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Services;

public interface IPerformanceService
{
    Task<GradeDto[]> GetGradesAsync(PerformanceFilter filter, CancellationToken ct);
    Task<AverageGradeDto> GetAverageAsync(PerformanceFilter filter, CancellationToken ct);
    Task<ServiceResult<GradeDto>> SaveGradeAsync(GradeInput input, CancellationToken ct);
    Task<ServiceResult<GradeDto>> UpdateGradeAsync(int id, GradeInput input, CancellationToken ct);
}

public class PerformanceService(StudentDbContext db) : IPerformanceService
{
    private IQueryable<Grade> Grades(PerformanceFilter f)
    {
        var q = db.Grades.AsNoTracking().Where(x => !x.Student.IsDeleted && !x.Student.Group.IsDeleted && !x.Discipline.IsDeleted);
        if (f.GroupId is int group) q = q.Where(x => x.Student.GroupId == group);
        if (f.StudentId is int student) q = q.Where(x => x.StudentId == student);
        if (f.DisciplineId is int discipline) q = q.Where(x => x.DisciplineId == discipline);
        if (f.SpecialityId is int speciality) q = q.Where(x => x.Student.Group.SpecialityId == speciality);
        if (f.Course is int course) q = q.Where(x => x.Student.Group.Course == course);
        return q;
    }

    public Task<GradeDto[]> GetGradesAsync(PerformanceFilter filter, CancellationToken ct) =>
        Grades(filter).OrderBy(x => x.GradeId).Select(x => new GradeDto(x.GradeId, x.Value, x.StudentId, x.DisciplineId)).ToArrayAsync(ct);

    public async Task<AverageGradeDto> GetAverageAsync(PerformanceFilter filter, CancellationToken ct)
    {
        var result = await Grades(filter).GroupBy(x => 1)
            .Select(g => new AverageGradeDto(g.Count(), g.Average(x => (double)x.Value))).SingleOrDefaultAsync(ct);
        return result ?? new AverageGradeDto(0, null);
    }

    public Task<ServiceResult<GradeDto>> SaveGradeAsync(GradeInput input, CancellationToken ct) =>
        SaveAsync(new Grade(), input, true, ct);

    public async Task<ServiceResult<GradeDto>> UpdateGradeAsync(int id, GradeInput input, CancellationToken ct)
    {
        var entity = await db.Grades.FindAsync(new object[] { id }, ct);
        return entity is null ? ServiceResult<GradeDto>.Failure(404, "Grade not found.")
            : await SaveAsync(entity, input, false, ct);
    }

    private async Task<ServiceResult<GradeDto>> SaveAsync(Grade entity, GradeInput input, bool isNew, CancellationToken ct)
    {
        if (input.Value is < 2 or > 5 ||
            !await db.Students.AnyAsync(x => x.StudentId == input.StudentId && !x.IsDeleted && !x.Group.IsDeleted, ct) ||
            !await db.Disciplines.AnyAsync(x => x.DisciplineId == input.DisciplineId && !x.IsDeleted, ct))
            return ServiceResult<GradeDto>.Failure(400, "Invalid grade, student or discipline.");
        entity.StudentId = input.StudentId;
        entity.DisciplineId = input.DisciplineId;
        entity.Value = input.Value;
        if (isNew) db.Grades.Add(entity);
        await db.SaveChangesAsync(ct);
        return ServiceResult<GradeDto>.Success(new(entity.GradeId, entity.Value, entity.StudentId, entity.DisciplineId), isNew ? 201 : 200);
    }
}

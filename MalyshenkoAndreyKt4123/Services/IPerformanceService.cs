using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Services;

public interface IPerformanceService
{
    Task<GradeDto[]> GetGradesAsync(PerformanceFilter filter, CancellationToken ct);
    Task<CreditDto[]> GetCreditsAsync(PerformanceFilter filter, CancellationToken ct);
    Task<AverageGradeDto> GetAverageAsync(PerformanceFilter filter, CancellationToken ct);
    Task<ServiceResult<GradeDto>> SaveGradeAsync(GradeInput input, CancellationToken ct);
    Task<ServiceResult<CreditDto>> SaveCreditAsync(CreditInput input, CancellationToken ct);
}

public class PerformanceService(StudentDbContext db) : IPerformanceService
{
    private IQueryable<Grade> Grades(PerformanceFilter f)
    {
        var q = db.Grades.AsNoTracking().Where(x => !x.Student.IsDeleted && !x.Student.Group.IsDeleted && !x.Discipline.IsDeleted);
        if (f.GroupId is int group) q = q.Where(x => x.Student.GroupId == group);
        if (f.StudentId is int student) q = q.Where(x => x.StudentId == student);
        if (f.DisciplineId is int discipline) q = q.Where(x => x.DisciplineId == discipline);
        if (f.AcademicYear is int year) q = q.Where(x => x.AcademicYear == year);
        return q;
    }

    public Task<GradeDto[]> GetGradesAsync(PerformanceFilter filter, CancellationToken ct) =>
        Grades(filter).OrderBy(x => x.Id).Select(x => new GradeDto(x.Id, x.StudentId, x.DisciplineId, x.AcademicYear, x.Value)).ToArrayAsync(ct);

    public async Task<CreditDto[]> GetCreditsAsync(PerformanceFilter f, CancellationToken ct)
    {
        var q = db.Credits.AsNoTracking().Where(x => !x.Student.IsDeleted && !x.Student.Group.IsDeleted && !x.Discipline.IsDeleted);
        if (f.GroupId is int group) q = q.Where(x => x.Student.GroupId == group);
        if (f.StudentId is int student) q = q.Where(x => x.StudentId == student);
        if (f.DisciplineId is int discipline) q = q.Where(x => x.DisciplineId == discipline);
        if (f.AcademicYear is int year) q = q.Where(x => x.AcademicYear == year);
        return await q.OrderBy(x => x.Id).Select(x => new CreditDto(x.Id, x.StudentId, x.DisciplineId, x.AcademicYear, x.Passed)).ToArrayAsync(ct);
    }

    public async Task<AverageGradeDto> GetAverageAsync(PerformanceFilter filter, CancellationToken ct)
    {
        var result = await Grades(filter).GroupBy(x => 1)
            .Select(g => new AverageGradeDto(g.Count(), g.Average(x => (double)x.Value))).SingleOrDefaultAsync(ct);
        return result ?? new AverageGradeDto(0, null);
    }

    public async Task<ServiceResult<GradeDto>> SaveGradeAsync(GradeInput input, CancellationToken ct)
    {
        if (input.Value is < 2 or > 5 || input.AcademicYear is < 1900 or > 2200
            || !await HasActiveReferences(input.StudentId, input.DisciplineId, ct))
            return ServiceResult<GradeDto>.Failure(400, "Invalid grade, year, student or discipline.");
        var entity = await db.Grades.SingleOrDefaultAsync(x => x.StudentId == input.StudentId &&
            x.DisciplineId == input.DisciplineId && x.AcademicYear == input.AcademicYear, ct);
        var isNew = entity is null;
        if (entity is null)
        {
            entity = new Grade { StudentId = input.StudentId, DisciplineId = input.DisciplineId, AcademicYear = input.AcademicYear };
            db.Grades.Add(entity);
        }
        entity.Value = input.Value;
        await db.SaveChangesAsync(ct);
        return ServiceResult<GradeDto>.Success(new(entity.Id, entity.StudentId, entity.DisciplineId, entity.AcademicYear, entity.Value), isNew ? 201 : 200);
    }

    public async Task<ServiceResult<CreditDto>> SaveCreditAsync(CreditInput input, CancellationToken ct)
    {
        if (input.Passed is null || input.AcademicYear is < 1900 or > 2200
            || !await HasActiveReferences(input.StudentId, input.DisciplineId, ct))
            return ServiceResult<CreditDto>.Failure(400, "Invalid credit, year, student or discipline.");
        var entity = await db.Credits.SingleOrDefaultAsync(x => x.StudentId == input.StudentId &&
            x.DisciplineId == input.DisciplineId && x.AcademicYear == input.AcademicYear, ct);
        var isNew = entity is null;
        if (entity is null)
        {
            entity = new Credit { StudentId = input.StudentId, DisciplineId = input.DisciplineId, AcademicYear = input.AcademicYear };
            db.Credits.Add(entity);
        }
        entity.Passed = input.Passed.Value;
        await db.SaveChangesAsync(ct);
        return ServiceResult<CreditDto>.Success(new(entity.Id, entity.StudentId, entity.DisciplineId, entity.AcademicYear, entity.Passed), isNew ? 201 : 200);
    }

    private async Task<bool> HasActiveReferences(int studentId, int disciplineId, CancellationToken ct) =>
        await db.Students.AnyAsync(x => x.Id == studentId && !x.IsDeleted && !x.Group.IsDeleted, ct)
        && await db.Disciplines.AnyAsync(x => x.Id == disciplineId && !x.IsDeleted, ct);
}

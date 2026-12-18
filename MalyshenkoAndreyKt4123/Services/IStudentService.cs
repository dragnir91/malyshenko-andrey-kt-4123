using Microsoft.EntityFrameworkCore;
using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Services;

public interface IStudentService
{
    Task<StudentDto[]> GetStudentsByGroupAsync(StudentFilter filter, CancellationToken ct);
    Task<StudentGradesDto[]> GetGradesByNameAsync(string fullName, CancellationToken ct);
    Task<ServiceResult<StudentDto>> CreateAsync(StudentInput input, CancellationToken ct);
    Task<ServiceResult<StudentDto>> UpdateAsync(int id, StudentInput input, CancellationToken ct);
    Task<ServiceResult<StudentDto>> DeleteAsync(int id, CancellationToken ct);
}

public class StudentService(StudentDbContext db) : IStudentService
{
    public async Task<StudentDto[]> GetStudentsByGroupAsync(StudentFilter filter, CancellationToken ct)
    {
        var query = db.Students.AsNoTracking();
        if (filter.GroupId is int groupId) query = query.Where(x => x.GroupId == groupId);
        if (!string.IsNullOrWhiteSpace(filter.GroupName)) query = query.Where(x => x.Group.Name == filter.GroupName);
        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            var name = filter.FullName.Trim();
            query = query.Where(x => (x.LastName + " " + x.FirstName).Contains(name)
                || (x.FirstName + " " + x.LastName).Contains(name));
        }
        if (filter.IsDeleted is bool deleted) query = query.Where(x => x.IsDeleted == deleted);
        return await query.OrderBy(x => x.StudentId).Select(x =>
            new StudentDto(x.StudentId, x.FirstName, x.LastName, x.GroupId, x.Group.Name, x.IsDeleted)).ToArrayAsync(ct);
    }

    public async Task<StudentGradesDto[]> GetGradesByNameAsync(string fullName, CancellationToken ct)
    {
        var name = string.Join(' ', fullName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .ToLowerInvariant();
        if (name.Length == 0) return [];

        return await db.Students.AsNoTracking()
            .Where(x => !x.IsDeleted && !x.Group.IsDeleted)
            .Where(x => (x.LastName + " " + x.FirstName).ToLower().Contains(name)
                || (x.FirstName + " " + x.LastName).ToLower().Contains(name))
            .OrderBy(x => x.StudentId)
            .Select(x => new StudentGradesDto(x.StudentId, x.FirstName, x.LastName, x.GroupId, x.Group.Name,
                x.Grades.Where(g => !g.Discipline.IsDeleted)
                    .OrderBy(g => g.GradeId)
                    .Select(g => new StudentGradeDto(g.GradeId, g.Value, g.DisciplineId, g.Discipline.Name))
                    .ToArray()))
            .ToArrayAsync(ct);
    }

    public async Task<ServiceResult<StudentDto>> CreateAsync(StudentInput input, CancellationToken ct)
    {
        var entity = new Student();
        return await SaveAsync(entity, input, true, ct);
    }

    public async Task<ServiceResult<StudentDto>> UpdateAsync(int id, StudentInput input, CancellationToken ct)
    {
        var entity = await db.Students.SingleOrDefaultAsync(x => x.StudentId == id && !x.IsDeleted, ct);
        return entity is null ? ServiceResult<StudentDto>.Failure(404, "Student not found.") :
            await SaveAsync(entity, input, false, ct);
    }

    public async Task<ServiceResult<StudentDto>> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await db.Students.Include(x => x.Group).SingleOrDefaultAsync(x => x.StudentId == id, ct);
        if (entity is null) return ServiceResult<StudentDto>.Failure(404, "Student not found.");
        entity.IsDeleted = true;
        await db.SaveChangesAsync(ct);
        return ServiceResult<StudentDto>.Success(ToDto(entity));
    }

    private async Task<ServiceResult<StudentDto>> SaveAsync(Student entity, StudentInput input, bool isNew, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.FirstName) || string.IsNullOrWhiteSpace(input.LastName)
            || input.FirstName.Length > 120 || input.LastName.Length > 120)
            return ServiceResult<StudentDto>.Failure(400, "Invalid student name.");
        var group = await db.Groups.SingleOrDefaultAsync(x => x.GroupId == input.GroupId && !x.IsDeleted, ct);
        if (group is null) return ServiceResult<StudentDto>.Failure(400, "Active group not found.");
        entity.FirstName = input.FirstName.Trim();
        entity.LastName = input.LastName.Trim();
        entity.GroupId = group.GroupId;
        entity.Group = group;
        if (isNew) db.Students.Add(entity);
        await db.SaveChangesAsync(ct);
        return ServiceResult<StudentDto>.Success(ToDto(entity), isNew ? 201 : 200);
    }

    private static StudentDto ToDto(Student x) =>
        new(x.StudentId, x.FirstName, x.LastName, x.GroupId, x.Group.Name, x.IsDeleted);
}

using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class StudentServiceTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;
    private static StudentDbContext NewContext() => new(
        new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static async Task<int> SpecialityId(StudentDbContext ctx, string code = "09.03.01")
        => (await new SpecialityService(ctx).CreateAsync(new() { Title = "Информатика", Code = code }, Ct)).Value!.SpecialityId;

    private static GroupInput GroupData(int specialityId, string name, int course = 4) =>
        new() { Name = name, SpecialityId = specialityId, Course = course };

    private static StudentInput StudentData(int groupId, string first = "Иван", string last = "Иванов") =>
        new() { GroupId = groupId, FirstName = first, LastName = last };

    [Fact]
    public async Task GetStudentsByGroupAsync_GroupName_ReturnsTwoStudents()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var groups = new GroupService(ctx);
        var students = new StudentService(ctx);
        var first = (await groups.CreateAsync(GroupData(sid, "KT-41-23"), Ct)).Value!;
        var second = (await groups.CreateAsync(GroupData(sid, "KT-42-23"), Ct)).Value!;
        await students.CreateAsync(StudentData(first.GroupId), Ct);
        await students.CreateAsync(StudentData(first.GroupId, "Анна", "Петрова"), Ct);
        await students.CreateAsync(StudentData(second.GroupId, "Олег", "Сидоров"), Ct);
        ctx.ChangeTracker.Clear();

        var result = await students.GetStudentsByGroupAsync(new() { GroupName = first.Name }, Ct);
        Assert.Equal(2, result.Length);
        Assert.All(result, x => Assert.Equal(first.GroupId, x.GroupId));
        Assert.Single(await students.GetStudentsByGroupAsync(new() { FullName = "Петрова Анна" }, Ct));
    }

    [Fact]
    public async Task GetGradesByNameAsync_ReturnsAllMatchesAndTheirGrades()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var group = (await new GroupService(ctx).CreateAsync(GroupData(sid, "КТ-41-23"), Ct)).Value!;
        var students = new StudentService(ctx);
        var first = (await students.CreateAsync(StudentData(group.GroupId, "Пётр", "Петров"), Ct)).Value!;
        var second = (await students.CreateAsync(StudentData(group.GroupId, "Василий", "Петров"), Ct)).Value!;
        var third = (await students.CreateAsync(StudentData(group.GroupId, "Антон", "Петров"), Ct)).Value!;
        await students.CreateAsync(StudentData(group.GroupId, "Пётр", "Сидоров"), Ct);
        var discipline = (await new DisciplineService(ctx).CreateAsync(new() { Name = "Математика" }, Ct)).Value!;
        var performance = new PerformanceService(ctx);
        await performance.SaveGradeAsync(new() { StudentId = first.StudentId, DisciplineId = discipline.DisciplineId, Value = 5 }, Ct);
        await performance.SaveGradeAsync(new() { StudentId = first.StudentId, DisciplineId = discipline.DisciplineId, Value = 2 }, Ct);
        await performance.SaveGradeAsync(new() { StudentId = second.StudentId, DisciplineId = discipline.DisciplineId, Value = 3 }, Ct);
        ctx.ChangeTracker.Clear();

        var result = await students.GetGradesByNameAsync("пЕТРОВ", Ct);
        Assert.Equal(new[] { first.StudentId, second.StudentId, third.StudentId }, result.Select(x => x.StudentId));
        Assert.Equal(new[] { 5, 2 }, result[0].Grades.Select(x => x.Value));
        Assert.All(result[0].Grades, x => Assert.Equal("Математика", x.DisciplineName));
        Assert.Equal(3, Assert.Single(result[1].Grades).Value);
        Assert.Empty(result[2].Grades);
        Assert.All(result, x => Assert.Equal(group.Name, x.GroupName));
        Assert.Equal(2, (await students.GetGradesByNameAsync("Пётр", Ct)).Length);
        Assert.Equal(first.StudentId, Assert.Single(await students.GetGradesByNameAsync("  пЁтр   ПЕТРОВ  ", Ct)).StudentId);
        Assert.Equal(first.StudentId, Assert.Single(await students.GetGradesByNameAsync("Петров Пётр", Ct)).StudentId);
        Assert.Empty(await students.GetGradesByNameAsync("Несуществующий", Ct));
        Assert.Empty(await students.GetGradesByNameAsync("   ", Ct));
    }

    [Fact]
    public async Task GetGradesByNameAsync_ExcludesLogicallyDeletedEntities()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var groups = new GroupService(ctx);
        var activeGroup = (await groups.CreateAsync(GroupData(sid, "КТ-41-23"), Ct)).Value!;
        var deletedGroup = (await groups.CreateAsync(GroupData(sid, "КТ-42-23"), Ct)).Value!;
        var students = new StudentService(ctx);
        var first = (await students.CreateAsync(StudentData(activeGroup.GroupId, "Иван", "Петров"), Ct)).Value!;
        var deleted = (await students.CreateAsync(StudentData(activeGroup.GroupId, "Андрей", "Петров"), Ct)).Value!;
        await students.CreateAsync(StudentData(deletedGroup.GroupId, "Сергей", "Петров"), Ct);
        var disciplines = new DisciplineService(ctx);
        var active = (await disciplines.CreateAsync(new() { Name = "Математика" }, Ct)).Value!;
        var inactive = (await disciplines.CreateAsync(new() { Name = "История" }, Ct)).Value!;
        var performance = new PerformanceService(ctx);
        await performance.SaveGradeAsync(new() { StudentId = first.StudentId, DisciplineId = active.DisciplineId, Value = 5 }, Ct);
        await performance.SaveGradeAsync(new() { StudentId = first.StudentId, DisciplineId = inactive.DisciplineId, Value = 3 }, Ct);
        await students.DeleteAsync(deleted.StudentId, Ct);
        await groups.DeleteAsync(deletedGroup.GroupId, Ct);
        await disciplines.DeleteAsync(inactive.DisciplineId, Ct);
        ctx.ChangeTracker.Clear();

        var result = Assert.Single(await students.GetGradesByNameAsync("Петров", Ct));
        Assert.Equal(first.StudentId, result.StudentId);
        Assert.Equal(5, Assert.Single(result.Grades).Value);
    }

    [Fact]
    public async Task DeleteAsync_GroupWithStudents_DeletesStudentsLogically()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var groups = new GroupService(ctx);
        var students = new StudentService(ctx);
        var group = (await groups.CreateAsync(GroupData(sid, "KT-41-23"), Ct)).Value!;
        var student = (await students.CreateAsync(StudentData(group.GroupId), Ct)).Value!;
        var other = (await groups.CreateAsync(GroupData(sid, "KT-42-23", 3), Ct)).Value!;
        await students.CreateAsync(StudentData(other.GroupId), Ct);
        await groups.DeleteAsync(group.GroupId, Ct);
        ctx.ChangeTracker.Clear();

        Assert.Empty(await students.GetStudentsByGroupAsync(new() { GroupId = group.GroupId }, Ct));
        var deleted = Assert.Single(await students.GetStudentsByGroupAsync(new() { GroupId = group.GroupId, IsDeleted = true }, Ct));
        Assert.Equal(student.StudentId, deleted.StudentId);
        Assert.Equal(2, await ctx.Students.CountAsync(Ct));
        Assert.Single(await groups.GetGroupsAsync(new() { Course = 3 }, Ct));
        Assert.Equal(400, (await students.CreateAsync(StudentData(group.GroupId), Ct)).Status);
    }

    [Fact]
    public async Task CreateAsync_DuplicateGroup_ReturnsConflict()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var groups = new GroupService(ctx);
        Assert.Equal(201, (await groups.CreateAsync(GroupData(sid, "KT-41-23"), Ct)).Status);
        Assert.Equal(409, (await groups.CreateAsync(GroupData(sid, "KT-41-23"), Ct)).Status);
        Assert.Single(await ctx.Groups.ToArrayAsync(Ct));
    }

    [Fact]
    public async Task CreateAsync_UnknownSpeciality_ReturnsBadRequest()
    {
        await using var ctx = NewContext();
        var groups = new GroupService(ctx);
        Assert.Equal(400, (await groups.CreateAsync(GroupData(999, "KT-41-23"), Ct)).Status);
        Assert.Empty(await ctx.Groups.ToArrayAsync(Ct));
    }

    [Fact]
    public async Task GetGroupsAsync_SpecialityAndCourse_FiltersBoth()
    {
        await using var ctx = NewContext();
        var a = await SpecialityId(ctx);
        var b = await SpecialityId(ctx, "09.03.02");
        var groups = new GroupService(ctx);
        var expected = (await groups.CreateAsync(GroupData(a, "KT-41-23"), Ct)).Value!;
        await groups.CreateAsync(GroupData(a, "KT-31-24", 3), Ct);
        await groups.CreateAsync(GroupData(b, "IT-41-23"), Ct);
        var result = Assert.Single(await groups.GetGroupsAsync(new() { SpecialityId = a, Course = 4 }, Ct));
        Assert.Equal(expected.GroupId, result.GroupId);
    }

    [Fact]
    public async Task SpecialityService_CreateFilterUpdateAndRejectDuplicateCode()
    {
        await using var ctx = NewContext();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информатика", Code = "09.03.01" };
        var result = await service.CreateAsync(input, Ct);
        Assert.Equal(201, result.Status);
        Assert.Equal(409, (await service.CreateAsync(input, Ct)).Status);
        input.Title = "Вычислительная техника";
        Assert.Equal(200, (await service.UpdateAsync(result.Value!.SpecialityId, input, Ct)).Status);
        Assert.Equal(input.Title, Assert.Single(await service.GetAsync(new() { Code = input.Code }, Ct)).Title);
    }

    [Fact]
    public async Task SaveAndUpdateGradeAsync_MultipleGrades_UpdatesByIdAndCalculatesAverage()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var group = (await new GroupService(ctx).CreateAsync(GroupData(sid, "KT-41-23"), Ct)).Value!;
        var students = new StudentService(ctx);
        var first = (await students.CreateAsync(StudentData(group.GroupId), Ct)).Value!;
        var second = (await students.CreateAsync(StudentData(group.GroupId, "Анна", "Петрова"), Ct)).Value!;
        var discipline = (await new DisciplineService(ctx).CreateAsync(new() { Name = "Математика" }, Ct)).Value!;
        var service = new PerformanceService(ctx);
        GradeInput Grade(int id, int value) =>
            new() { StudentId = id, DisciplineId = discipline.DisciplineId, Value = value };

        var added = await service.SaveGradeAsync(Grade(first.StudentId, 5), Ct);
        Assert.Equal(201, added.Status);
        Assert.Equal(201, (await service.SaveGradeAsync(Grade(second.StudentId, 3), Ct)).Status);
        Assert.Equal(201, (await service.SaveGradeAsync(Grade(first.StudentId, 2), Ct)).Status);
        Assert.Equal(200, (await service.UpdateGradeAsync(added.Value!.GradeId, Grade(first.StudentId, 4), Ct)).Status);
        Assert.Equal(400, (await service.SaveGradeAsync(Grade(first.StudentId, 6), Ct)).Status);
        Assert.Equal(404, (await service.UpdateGradeAsync(999, Grade(first.StudentId, 4), Ct)).Status);
        ctx.ChangeTracker.Clear();

        var average = await service.GetAverageAsync(new() { GroupId = group.GroupId, DisciplineId = discipline.DisciplineId, Course = 4 }, Ct);
        Assert.Equal(3, average.Count);
        Assert.Equal(3.0, average.Average);
        var grades = await service.GetGradesAsync(new() { StudentId = first.StudentId }, Ct);
        Assert.Equal(2, grades.Length);
        Assert.Equal(4, Assert.Single(grades, x => x.GradeId == added.Value.GradeId).Value);
        Assert.Null((await service.GetAverageAsync(new() { Course = 3 }, Ct)).Average);
    }

    [Fact]
    public async Task SaveGradeAsync_DeletedDiscipline_ExcludesGradeAndRejectsNewGrade()
    {
        await using var ctx = NewContext();
        var sid = await SpecialityId(ctx);
        var group = (await new GroupService(ctx).CreateAsync(GroupData(sid, "KT-41-23"), Ct)).Value!;
        var student = (await new StudentService(ctx).CreateAsync(StudentData(group.GroupId), Ct)).Value!;
        var disciplines = new DisciplineService(ctx);
        var subject = (await disciplines.CreateAsync(new() { Name = "История" }, Ct)).Value!;
        var service = new PerformanceService(ctx);
        var input = new GradeInput { StudentId = student.StudentId, DisciplineId = subject.DisciplineId, Value = 4 };
        Assert.Equal(201, (await service.SaveGradeAsync(input, Ct)).Status);
        await disciplines.DeleteAsync(subject.DisciplineId, Ct);
        ctx.ChangeTracker.Clear();

        Assert.Empty(await service.GetGradesAsync(new(), Ct));
        Assert.Equal(400, (await service.SaveGradeAsync(input, Ct)).Status);
        Assert.Single(await ctx.Grades.ToArrayAsync(Ct));
    }
}

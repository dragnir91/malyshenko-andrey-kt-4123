using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;
using MalyshenkoAndreyKt4123.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class StudentServiceTests
{
    private static StudentDbContext NewContext() => new(
        new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static GroupInput GroupData(string name, int year = 2023) =>
        new() { GroupName = name, Specialty = "Информатика", AdmissionYear = year };

    private static StudentInput StudentData(int groupId, string first = "Иван", string last = "Иванов") =>
        new() { GroupId = groupId, FirstName = first, LastName = last };

    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task GetStudentsByGroupAsync_GroupName_ReturnsTwoStudents()
    {
        await using var ctx = NewContext();
        var groups = new GroupService(ctx);
        var students = new StudentService(ctx);
        var first = (await groups.CreateAsync(GroupData("KT-41-23"), Ct)).Value!;
        var second = (await groups.CreateAsync(GroupData("KT-42-23"), Ct)).Value!;
        await students.CreateAsync(StudentData(first.Id), Ct);
        await students.CreateAsync(StudentData(first.Id, "Анна", "Петрова"), Ct);
        await students.CreateAsync(StudentData(second.Id, "Олег", "Сидоров"), Ct);
        ctx.ChangeTracker.Clear();

        var result = await students.GetStudentsByGroupAsync(new() { GroupName = first.GroupName }, Ct);

        Assert.Equal(2, result.Length);
        Assert.All(result, x => Assert.Equal(first.Id, x.GroupId));
        Assert.Single(await students.GetStudentsByGroupAsync(new() { FullName = "Петрова Анна" }, Ct));
    }

    [Fact]
    public async Task DeleteAsync_GroupWithStudents_DeletesStudentsLogically()
    {
        await using var ctx = NewContext();
        var groups = new GroupService(ctx);
        var students = new StudentService(ctx);
        var group = (await groups.CreateAsync(GroupData("KT-41-23"), Ct)).Value!;
        var student = (await students.CreateAsync(StudentData(group.Id), Ct)).Value!;
        var other = (await groups.CreateAsync(GroupData("KT-42-23", 2024), Ct)).Value!;
        await students.CreateAsync(StudentData(other.Id), Ct);

        await groups.DeleteAsync(group.Id, Ct);
        ctx.ChangeTracker.Clear();

        Assert.Empty(await students.GetStudentsByGroupAsync(new() { GroupId = group.Id }, Ct));
        var deleted = Assert.Single(await students.GetStudentsByGroupAsync(new() { GroupId = group.Id, IsDeleted = true }, Ct));
        Assert.Equal(student.Id, deleted.Id);
        Assert.Equal(2, await ctx.Students.CountAsync(Ct));
        Assert.Single(await groups.GetGroupsAsync(new() { AdmissionYear = 2024 }, Ct));
        Assert.Equal(400, (await students.CreateAsync(StudentData(group.Id), Ct)).Status);
    }

    [Fact]
    public async Task CreateAsync_DuplicateGroup_ReturnsConflict()
    {
        await using var ctx = NewContext();
        var groups = new GroupService(ctx);
        Assert.Equal(201, (await groups.CreateAsync(GroupData("KT-41-23"), Ct)).Status);
        Assert.Equal(409, (await groups.CreateAsync(GroupData("KT-41-23"), Ct)).Status);
        Assert.Single(await ctx.Groups.ToArrayAsync(Ct));
    }

    [Fact]
    public async Task SaveGradeAsync_SameStudentSubjectYear_UpdatesAndCalculatesAverage()
    {
        await using var ctx = NewContext();
        var group = (await new GroupService(ctx).CreateAsync(GroupData("KT-41-23"), Ct)).Value!;
        var students = new StudentService(ctx);
        var first = (await students.CreateAsync(StudentData(group.Id), Ct)).Value!;
        var second = (await students.CreateAsync(StudentData(group.Id, "Анна", "Петрова"), Ct)).Value!;
        var discipline = (await new DisciplineService(ctx).CreateAsync(
            new() { Name = "Математика", Direction = DisciplineDirection.Technical }, Ct)).Value!;
        var service = new PerformanceService(ctx);
        GradeInput Grade(int id, int value, int year = 2026) =>
            new() { StudentId = id, DisciplineId = discipline.Id, AcademicYear = year, Value = value };

        Assert.Equal(201, (await service.SaveGradeAsync(Grade(first.Id, 5), Ct)).Status);
        Assert.Equal(201, (await service.SaveGradeAsync(Grade(second.Id, 3), Ct)).Status);
        Assert.Equal(200, (await service.SaveGradeAsync(Grade(first.Id, 4), Ct)).Status);
        Assert.Equal(400, (await service.SaveGradeAsync(Grade(first.Id, 6), Ct)).Status);
        Assert.Equal(201, (await service.SaveGradeAsync(Grade(first.Id, 5, 2025), Ct)).Status);
        ctx.ChangeTracker.Clear();

        var average = await service.GetAverageAsync(new() { GroupId = group.Id, DisciplineId = discipline.Id, AcademicYear = 2026 }, Ct);
        Assert.Equal(2, average.Count);
        Assert.Equal(3.5, average.Average);
        Assert.Equal(4, Assert.Single(await service.GetGradesAsync(new() { StudentId = first.Id, AcademicYear = 2026 }, Ct)).Value);
        Assert.Null((await service.GetAverageAsync(new() { AcademicYear = 2024 }, Ct)).Average);
    }

    [Fact]
    public async Task SaveCreditAsync_UpdatesAndExcludesDeletedDiscipline()
    {
        await using var ctx = NewContext();
        var group = (await new GroupService(ctx).CreateAsync(GroupData("KT-41-23"), Ct)).Value!;
        var student = (await new StudentService(ctx).CreateAsync(StudentData(group.Id), Ct)).Value!;
        var disciplines = new DisciplineService(ctx);
        var subject = (await disciplines.CreateAsync(new() { Name = "История", Direction = DisciplineDirection.Humanities }, Ct)).Value!;
        var service = new PerformanceService(ctx);
        var input = new CreditInput { StudentId = student.Id, DisciplineId = subject.Id, AcademicYear = 2026, Passed = false };

        Assert.Equal(201, (await service.SaveCreditAsync(input, Ct)).Status);
        input.Passed = true;
        Assert.Equal(200, (await service.SaveCreditAsync(input, Ct)).Status);
        Assert.True(Assert.Single(await service.GetCreditsAsync(new() { StudentId = student.Id }, Ct)).Passed);
        await disciplines.DeleteAsync(subject.Id, Ct);
        ctx.ChangeTracker.Clear();

        Assert.Empty(await service.GetCreditsAsync(new(), Ct));
        Assert.Equal(400, (await service.SaveCreditAsync(input, Ct)).Status);
        Assert.Single(await ctx.Credits.ToArrayAsync(Ct));
    }
}

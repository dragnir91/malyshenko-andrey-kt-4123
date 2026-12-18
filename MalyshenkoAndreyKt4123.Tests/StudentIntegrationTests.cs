using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;
using MalyshenkoAndreyKt4123.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class StudentIntegrationTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    // Каждому тесту создаётся своя база в памяти с одинаковыми исходными данными.
    private static async Task<StudentDbContext> NewContextAsync()
    {
        var options = new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var ctx = new StudentDbContext(options);

        ctx.Specialitys.AddRange(
            new Speciality { SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04" },
            new Speciality { SpecialityId = 2, Title = "Информатика", Code = "09.03.01" });

        ctx.Groups.AddRange(
            new Group { GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1 },
            new Group { GroupId = 2, Name = "КТ-32-23", Course = 3, SpecialityId = 1 },
            new Group { GroupId = 3, Name = "ИТ-41-23", Course = 4, SpecialityId = 2 });

        ctx.Students.AddRange(
            new Student { StudentId = 1, FirstName = "Пётр", LastName = "Петров", GroupId = 1 },
            new Student { StudentId = 2, FirstName = "Василий", LastName = "Петров", GroupId = 1 },
            new Student { StudentId = 3, FirstName = "Антон", LastName = "Петров", GroupId = 2 },
            new Student { StudentId = 4, FirstName = "Пётр", LastName = "Сидоров", GroupId = 2 });

        ctx.Disciplines.AddRange(
            new Discipline { DisciplineId = 1, Name = "Математика" },
            new Discipline { DisciplineId = 2, Name = "История" });

        ctx.Grades.AddRange(
            new Grade { GradeId = 1, StudentId = 1, DisciplineId = 1, Value = 5 },
            new Grade { GradeId = 2, StudentId = 1, DisciplineId = 2, Value = 2 },
            new Grade { GradeId = 3, StudentId = 2, DisciplineId = 1, Value = 2 },
            new Grade { GradeId = 4, StudentId = 4, DisciplineId = 1, Value = 4 });

        await ctx.SaveChangesAsync(Ct);
        ctx.ChangeTracker.Clear();
        return ctx;
    }

    // Проверяет, что поиск по названию группы возвращает двух её студентов.
    [Fact]
    public async Task GetStudentsByGroupAsync_KT4123_TwoStudents()
    {
        // Arrange
        await using var ctx = await NewContextAsync();
        var service = new StudentService(ctx);
        var filter = new StudentFilter { GroupName = "КТ-41-23" };

        // Act
        var result = await service.GetStudentsByGroupAsync(filter, Ct);

        // Assert
        Assert.Equal(new[] { 1, 2 }, result.Select(x => x.StudentId).ToArray());
    }

    // Проверяет, что поиск по ФИО возвращает нужного студента.
    [Fact]
    public async Task GetStudentsByGroupAsync_FullName_OneStudent()
    {
        await using var ctx = await NewContextAsync();
        var service = new StudentService(ctx);

        var result = await service.GetStudentsByGroupAsync(new StudentFilter { FullName = "Петров Пётр" }, Ct);

        Assert.Equal(new[] { 1 }, result.Select(x => x.StudentId).ToArray());
    }

    // Проверяет поиск оценок по имени, фамилии и ФИО, в том числе с лишними пробелами.
    [Theory]
    [InlineData("пЕТРОВ", new int[] { 5, 2, 2 })]
    [InlineData("Пётр", new int[] { 5, 2, 4 })]
    [InlineData("  пЁтр   ПЕТРОВ  ", new int[] { 5, 2 })]
    [InlineData("Петров Пётр", new int[] { 5, 2 })]
    [InlineData("Антон", new int[] { })]
    [InlineData("Несуществующий", new int[] { })]
    [InlineData("   ", new int[] { })]
    public async Task GetGradesByNameAsync_SearchText_ExpectedGrades(string name, int[] expected)
    {
        await using var ctx = await NewContextAsync();
        var service = new StudentService(ctx);

        var result = await service.GetGradesByNameAsync(name, Ct);

        Assert.Equal(expected, result);
    }

    // Проверяет, что оценки удалённого студента не возвращаются.
    [Fact]
    public async Task GetGradesByNameAsync_DeletedStudent_ExcludesGrades()
    {
        await using var ctx = await NewContextAsync();
        var service = new StudentService(ctx);
        await service.DeleteAsync(2, Ct);

        var result = await service.GetGradesByNameAsync("Петров", Ct);

        Assert.Equal(new[] { 5, 2 }, result);
    }

    // Проверяет, что оценки студентов удалённой группы не возвращаются.
    [Fact]
    public async Task GetGradesByNameAsync_DeletedGroup_ExcludesGrades()
    {
        await using var ctx = await NewContextAsync();
        var group = await ctx.Groups.FindAsync(1);
        group!.IsDeleted = true;
        await ctx.SaveChangesAsync(Ct);
        var service = new StudentService(ctx);

        var result = await service.GetGradesByNameAsync("Пётр", Ct);

        Assert.Equal(new[] { 4 }, result);
    }

    // Проверяет, что оценки по удалённой дисциплине не возвращаются.
    [Fact]
    public async Task GetGradesByNameAsync_DeletedDiscipline_ExcludesGrades()
    {
        await using var ctx = await NewContextAsync();
        await new DisciplineService(ctx).DeleteAsync(2, Ct);
        var service = new StudentService(ctx);

        var result = await service.GetGradesByNameAsync("Петров Пётр", Ct);

        Assert.Equal(new[] { 5 }, result);
    }

    // Проверяет, что после удаления группы оба её студента остаются в базе с флагом удаления.
    [Fact]
    public async Task DeleteAsync_GroupWithStudents_TwoDeletedStudents()
    {
        await using var ctx = await NewContextAsync();
        var service = new GroupService(ctx);

        await service.DeleteAsync(1, Ct);
        var count = await ctx.Students.CountAsync(x => x.GroupId == 1 && x.IsDeleted, Ct);

        Assert.Equal(2, count);
    }

    // Проверяет, что студенты удалённой группы не отображаются в обычном поиске.
    [Fact]
    public async Task GetStudentsByGroupAsync_DeletedGroup_NoStudents()
    {
        await using var ctx = await NewContextAsync();
        await new GroupService(ctx).DeleteAsync(1, Ct);
        var service = new StudentService(ctx);

        var result = await service.GetStudentsByGroupAsync(new StudentFilter { GroupId = 1 }, Ct);

        Assert.Empty(result);
    }

    // Проверяет, что нельзя добавить студента в удалённую группу.
    [Fact]
    public async Task CreateAsync_StudentInDeletedGroup_BadRequest()
    {
        await using var ctx = await NewContextAsync();
        await new GroupService(ctx).DeleteAsync(1, Ct);
        var service = new StudentService(ctx);
        var input = new StudentInput { FirstName = "Иван", LastName = "Иванов", GroupId = 1 };

        var result = await service.CreateAsync(input, Ct);

        Assert.Equal(400, result.Status);
    }

    // Проверяет, что повторное создание группы с тем же названием запрещено.
    [Fact]
    public async Task CreateAsync_DuplicateGroup_Conflict()
    {
        await using var ctx = await NewContextAsync();
        var service = new GroupService(ctx);
        var input = new GroupInput { Name = "КТ-41-23", Course = 4, SpecialityId = 1 };

        var result = await service.CreateAsync(input, Ct);

        Assert.Equal(409, result.Status);
    }

    // Проверяет, что группу нельзя создать для несуществующей специальности.
    [Fact]
    public async Task CreateAsync_UnknownSpeciality_BadRequest()
    {
        await using var ctx = await NewContextAsync();
        var service = new GroupService(ctx);
        var input = new GroupInput { Name = "КТ-42-23", Course = 4, SpecialityId = 999 };

        var result = await service.CreateAsync(input, Ct);

        Assert.Equal(400, result.Status);
    }

    // Проверяет, что поиск групп учитывает одновременно специальность и курс.
    [Fact]
    public async Task GetGroupsAsync_SpecialityAndCourse_OneGroup()
    {
        await using var ctx = await NewContextAsync();
        var service = new GroupService(ctx);
        var filter = new GroupFilter { SpecialityId = 1, Course = 4 };

        var result = await service.GetGroupsAsync(filter, Ct);

        Assert.Equal(new[] { 1 }, result.Select(x => x.GroupId).ToArray());
    }

    // Проверяет, что специальность с правильным кодом создаётся.
    [Fact]
    public async Task CreateAsync_ValidSpeciality_Created()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информационные системы", Code = "09.03.02" };

        var result = await service.CreateAsync(input, Ct);

        Assert.Equal(201, result.Status);
    }

    // Проверяет, что нельзя создать специальность с уже существующим кодом.
    [Fact]
    public async Task CreateAsync_DuplicateSpecialityCode_Conflict()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информатика", Code = "09.03.01" };

        var result = await service.CreateAsync(input, Ct);

        Assert.Equal(409, result.Status);
    }

    // Проверяет, что по коду находится только нужная специальность.
    [Fact]
    public async Task GetAsync_SpecialityCode_OneSpeciality()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);

        var result = await service.GetAsync(new SpecialityFilter { Code = "09.03.04" }, Ct);

        Assert.Equal(new[] { 1 }, result.Select(x => x.SpecialityId).ToArray());
    }

    // Проверяет, что новое название специальности сохраняется в базе.
    [Fact]
    public async Task UpdateAsync_SpecialityTitle_TitleChanged()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Вычислительная техника", Code = "09.03.01" };

        await service.UpdateAsync(2, input, Ct);
        var title = await ctx.Specialitys.Where(x => x.SpecialityId == 2).Select(x => x.Title).SingleAsync(Ct);

        Assert.Equal("Вычислительная техника", title);
    }

    // Проверяет, что при создании специальности с неправильным кодом возвращается ошибка 400.
    [Fact]
    public async Task CreateAsync_InvalidSpecialityCode_BadRequest()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информатика", Code = "09-03-04" };

        var result = await service.CreateAsync(input, Ct);

        Assert.Equal(400, result.Status);
    }

    // Проверяет, что специальность с неправильным кодом не сохраняется в базе.
    [Fact]
    public async Task CreateAsync_InvalidSpecialityCode_NoNewRecord()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информатика", Code = "09-03-04" };

        await service.CreateAsync(input, Ct);
        var count = await ctx.Specialitys.CountAsync(Ct);

        Assert.Equal(2, count);
    }

    // Проверяет, что при изменении специальности на неправильный код возвращается ошибка 400.
    [Fact]
    public async Task UpdateAsync_InvalidSpecialityCode_BadRequest()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информатика", Code = "09-03-04" };

        var result = await service.UpdateAsync(1, input, Ct);

        Assert.Equal(400, result.Status);
    }

    // Проверяет, что после неправильного редактирования специальность сохраняет прежние данные.
    [Fact]
    public async Task UpdateAsync_InvalidSpecialityCode_DataUnchanged()
    {
        await using var ctx = await NewContextAsync();
        var service = new SpecialityService(ctx);
        var input = new SpecialityInput { Title = "Информатика", Code = "09-03-04" };

        await service.UpdateAsync(1, input, Ct);
        var result = await ctx.Specialitys.Where(x => x.SpecialityId == 1)
            .Select(x => new SpecialityDto(x.SpecialityId, x.Title, x.Code)).SingleAsync(Ct);

        Assert.Equal(new SpecialityDto(1, "Программная инженерия", "09.03.04"), result);
    }

    // Проверяет, что новую оценку можно сохранить студенту, у которого уже есть оценки.
    [Fact]
    public async Task SaveGradeAsync_ExistingGrades_ThreeGrades()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);
        var input = new GradeInput { StudentId = 1, DisciplineId = 1, Value = 4 };

        await service.SaveGradeAsync(input, Ct);
        var count = await ctx.Grades.CountAsync(x => x.StudentId == 1, Ct);

        Assert.Equal(3, count);
    }

    // Проверяет, что значение выбранной оценки изменяется в базе.
    [Fact]
    public async Task UpdateGradeAsync_GradeId_GradeChanged()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);
        var input = new GradeInput { StudentId = 1, DisciplineId = 1, Value = 4 };

        await service.UpdateGradeAsync(1, input, Ct);
        var result = await ctx.Grades.Where(x => x.GradeId == 1).Select(x => x.Value).SingleAsync(Ct);

        Assert.Equal(4, result);
    }

    // Проверяет, что нельзя поставить оценку выше пяти.
    [Fact]
    public async Task SaveGradeAsync_ValueSix_BadRequest()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);
        var input = new GradeInput { StudentId = 1, DisciplineId = 1, Value = 6 };

        var result = await service.SaveGradeAsync(input, Ct);

        Assert.Equal(400, result.Status);
    }

    // Проверяет, что при изменении несуществующей оценки возвращается ошибка 404.
    [Fact]
    public async Task UpdateGradeAsync_UnknownGrade_NotFound()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);
        var input = new GradeInput { StudentId = 1, DisciplineId = 1, Value = 4 };

        var result = await service.UpdateGradeAsync(999, input, Ct);

        Assert.Equal(404, result.Status);
    }

    // Проверяет количество оценок и средний балл первой группы.
    [Fact]
    public async Task GetAverageAsync_GroupOne_AverageThree()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);

        var result = await service.GetAverageAsync(new PerformanceFilter { GroupId = 1, Course = 4 }, Ct);

        Assert.Equal(new AverageGradeDto(3, 3.0), result);
    }

    // Проверяет, что средний балл не вычисляется, если оценок нет.
    [Fact]
    public async Task GetAverageAsync_WithoutGrades_NullAverage()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);

        var result = await service.GetAverageAsync(new PerformanceFilter { Course = 5 }, Ct);

        Assert.Null(result.Average);
    }

    // Проверяет, что поиск возвращает только оценки выбранного студента.
    [Fact]
    public async Task GetGradesAsync_StudentOne_TwoGrades()
    {
        await using var ctx = await NewContextAsync();
        var service = new PerformanceService(ctx);

        var result = await service.GetGradesAsync(new PerformanceFilter { StudentId = 1 }, Ct);

        Assert.Equal(new[] { 1, 2 }, result.Select(x => x.GradeId).ToArray());
    }

    // Проверяет, что оценка по удалённой дисциплине не выдаётся при поиске.
    [Fact]
    public async Task GetGradesAsync_DeletedDiscipline_ThreeGrades()
    {
        await using var ctx = await NewContextAsync();
        await new DisciplineService(ctx).DeleteAsync(2, Ct);
        var service = new PerformanceService(ctx);

        var result = await service.GetGradesAsync(new PerformanceFilter(), Ct);

        Assert.Equal(new[] { 1, 3, 4 }, result.Select(x => x.GradeId).ToArray());
    }

    // Проверяет, что нельзя поставить новую оценку по удалённой дисциплине.
    [Fact]
    public async Task SaveGradeAsync_DeletedDiscipline_BadRequest()
    {
        await using var ctx = await NewContextAsync();
        await new DisciplineService(ctx).DeleteAsync(2, Ct);
        var service = new PerformanceService(ctx);
        var input = new GradeInput { StudentId = 1, DisciplineId = 2, Value = 4 };

        var result = await service.SaveGradeAsync(input, Ct);

        Assert.Equal(400, result.Status);
    }

    // Проверяет, что оценки по удалённой дисциплине остаются в базе.
    [Fact]
    public async Task DeleteAsync_Discipline_GradesRemainInDatabase()
    {
        await using var ctx = await NewContextAsync();
        var service = new DisciplineService(ctx);

        await service.DeleteAsync(2, Ct);
        var count = await ctx.Grades.CountAsync(x => x.DisciplineId == 2, Ct);

        Assert.Equal(1, count);
    }
}

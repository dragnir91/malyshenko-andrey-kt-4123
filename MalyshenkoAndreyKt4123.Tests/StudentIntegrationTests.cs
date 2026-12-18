using MalyshenkoAndreyKt4123.Contracts;
using MalyshenkoAndreyKt4123.Data;
using MalyshenkoAndreyKt4123.Data.Models;
using MalyshenkoAndreyKt4123.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class StudentIntegrationTests
{
    // Для каждого теста создаётся отдельная база данных в памяти.
    private readonly DbContextOptions<StudentDbContext> _dbContextOptions =
        new DbContextOptionsBuilder<StudentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

    // Проверяет, что поиск по названию группы возвращает двух студентов.
    [Fact]
    public async Task GetStudentsByGroupAsync_KT4123_TwoStudents()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var studentService = new StudentService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });

        var groups = new List<Group>
        {
            new Group { GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1 },
            new Group { GroupId = 2, Name = "КТ-42-23", Course = 4, SpecialityId = 1 }
        };
        await ctx.Set<Group>().AddRangeAsync(groups);

        var students = new List<Student>
        {
            new Student { StudentId = 1, FirstName = "Иван", LastName = "Иванов", GroupId = 1 },
            new Student { StudentId = 2, FirstName = "Пётр", LastName = "Петров", GroupId = 2 },
            new Student { StudentId = 3, FirstName = "Сидор", LastName = "Сидоров", GroupId = 1 }
        };
        await ctx.Set<Student>().AddRangeAsync(students);
        await ctx.SaveChangesAsync();

        // Act
        var filter = new StudentFilter { GroupName = "КТ-41-23" };
        var result = await studentService.GetStudentsByGroupAsync(filter, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Length);
    }

    // Проверяет, что поиск по ФИО возвращает одного студента.
    [Fact]
    public async Task GetStudentsByGroupAsync_FullName_OneStudent()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var studentService = new StudentService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });
        await ctx.Set<Group>().AddAsync(new Group
        {
            GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1
        });
        await ctx.Set<Student>().AddRangeAsync(
            new Student { StudentId = 1, FirstName = "Пётр", LastName = "Петров", GroupId = 1 },
            new Student { StudentId = 2, FirstName = "Василий", LastName = "Петров", GroupId = 1 });
        await ctx.SaveChangesAsync();

        // Act
        var filter = new StudentFilter { FullName = "Петров Пётр" };
        var result = await studentService.GetStudentsByGroupAsync(filter, CancellationToken.None);

        // Assert
        Assert.Single(result);
    }

    // Проверяет, что поиск по фамилии возвращает оценки всех студентов с этой фамилией.
    [Fact]
    public async Task GetGradesByNameAsync_Petrov_TwoGrades()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var studentService = new StudentService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });
        await ctx.Set<Group>().AddAsync(new Group
        {
            GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1
        });
        await ctx.Set<Student>().AddRangeAsync(
            new Student { StudentId = 1, FirstName = "Пётр", LastName = "Петров", GroupId = 1 },
            new Student { StudentId = 2, FirstName = "Василий", LastName = "Петров", GroupId = 1 },
            new Student { StudentId = 3, FirstName = "Иван", LastName = "Иванов", GroupId = 1 });
        await ctx.Set<Discipline>().AddAsync(new Discipline
        {
            DisciplineId = 1, Name = "Операционные системы"
        });
        await ctx.Set<Grade>().AddRangeAsync(
            new Grade { GradeId = 1, Value = 5, StudentId = 1, DisciplineId = 1 },
            new Grade { GradeId = 2, Value = 2, StudentId = 2, DisciplineId = 1 },
            new Grade { GradeId = 3, Value = 4, StudentId = 3, DisciplineId = 1 });
        await ctx.SaveChangesAsync();

        // Act
        var result = await studentService.GetGradesByNameAsync("Петров", CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Length);
    }

    // Проверяет, что оценки удалённого студента не попадают в результат поиска.
    [Fact]
    public async Task GetGradesByNameAsync_DeletedStudent_OneGrade()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var studentService = new StudentService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });
        await ctx.Set<Group>().AddAsync(new Group
        {
            GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1
        });
        await ctx.Set<Student>().AddRangeAsync(
            new Student { StudentId = 1, FirstName = "Пётр", LastName = "Петров", GroupId = 1 },
            new Student { StudentId = 2, FirstName = "Василий", LastName = "Петров", GroupId = 1, IsDeleted = true });
        await ctx.Set<Discipline>().AddAsync(new Discipline
        {
            DisciplineId = 1, Name = "Операционные системы"
        });
        await ctx.Set<Grade>().AddRangeAsync(
            new Grade { GradeId = 1, Value = 5, StudentId = 1, DisciplineId = 1 },
            new Grade { GradeId = 2, Value = 2, StudentId = 2, DisciplineId = 1 });
        await ctx.SaveChangesAsync();

        // Act
        var result = await studentService.GetGradesByNameAsync("Петров", CancellationToken.None);

        // Assert
        Assert.Single(result);
    }

    // Проверяет, что при удалении группы оба её студента помечаются удалёнными.
    [Fact]
    public async Task DeleteAsync_GroupWithStudents_TwoDeletedStudents()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var groupService = new GroupService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });
        await ctx.Set<Group>().AddAsync(new Group
        {
            GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1
        });
        await ctx.Set<Student>().AddRangeAsync(
            new Student { StudentId = 1, FirstName = "Иван", LastName = "Иванов", GroupId = 1 },
            new Student { StudentId = 2, FirstName = "Пётр", LastName = "Петров", GroupId = 1 });
        await ctx.SaveChangesAsync();

        // Act
        await groupService.DeleteAsync(1, CancellationToken.None);
        var count = await ctx.Students.CountAsync(x => x.IsDeleted);

        // Assert
        Assert.Equal(2, count);
    }

    // Проверяет, что фильтр по специальности и курсу возвращает одну подходящую группу.
    [Fact]
    public async Task GetGroupsAsync_SpecialityAndCourse_OneGroup()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var groupService = new GroupService(ctx);

        await ctx.Set<Speciality>().AddRangeAsync(
            new Speciality { SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04" },
            new Speciality { SpecialityId = 2, Title = "Информатика", Code = "09.03.01" });
        await ctx.Set<Group>().AddRangeAsync(
            new Group { GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1 },
            new Group { GroupId = 2, Name = "КТ-31-23", Course = 3, SpecialityId = 1 },
            new Group { GroupId = 3, Name = "КТ-42-23", Course = 4, SpecialityId = 2 });
        await ctx.SaveChangesAsync();

        // Act
        var filter = new GroupFilter { SpecialityId = 1, Course = 4 };
        var result = await groupService.GetGroupsAsync(filter, CancellationToken.None);

        // Assert
        Assert.Single(result);
    }

    // Проверяет, что при изменении специальности на неправильный код возвращается ошибка 400.
    [Fact]
    public async Task UpdateAsync_InvalidSpecialityCode_BadRequest()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var specialityService = new SpecialityService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });
        await ctx.SaveChangesAsync();

        // Act
        var input = new SpecialityInput { Title = "Программная инженерия", Code = "09-03-04" };
        var result = await specialityService.UpdateAsync(1, input, CancellationToken.None);

        // Assert
        Assert.Equal(400, result.Status);
    }

    // Проверяет, что средний балл по двум оценкам 5 и 3 равен четырём.
    [Fact]
    public async Task GetAverageAsync_TwoGrades_AverageFour()
    {
        // Arrange
        await using var ctx = new StudentDbContext(_dbContextOptions);
        var performanceService = new PerformanceService(ctx);

        await ctx.Set<Speciality>().AddAsync(new Speciality
        {
            SpecialityId = 1, Title = "Программная инженерия", Code = "09.03.04"
        });
        await ctx.Set<Group>().AddAsync(new Group
        {
            GroupId = 1, Name = "КТ-41-23", Course = 4, SpecialityId = 1
        });
        await ctx.Set<Student>().AddAsync(new Student
        {
            StudentId = 1, FirstName = "Иван", LastName = "Иванов", GroupId = 1
        });
        await ctx.Set<Discipline>().AddAsync(new Discipline
        {
            DisciplineId = 1, Name = "Операционные системы"
        });
        await ctx.Set<Grade>().AddRangeAsync(
            new Grade { GradeId = 1, Value = 5, StudentId = 1, DisciplineId = 1 },
            new Grade { GradeId = 2, Value = 3, StudentId = 1, DisciplineId = 1 });
        await ctx.SaveChangesAsync();

        // Act
        var filter = new PerformanceFilter { StudentId = 1 };
        var result = await performanceService.GetAverageAsync(filter, CancellationToken.None);

        // Assert
        Assert.Equal(4.0, result.Average);
    }
}

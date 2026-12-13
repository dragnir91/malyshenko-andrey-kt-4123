using System.ComponentModel.DataAnnotations;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Contracts;

public static class GroupNameValidator
{
    public const string Pattern = @"\A\p{L}{2,6}-[0-9]{2}-[0-9]{2}\z";
    public static bool IsValid(string? name) =>
        name is not null && System.Text.RegularExpressions.Regex.IsMatch(name, Pattern);
}

public class GroupFilter
{
    public string? Specialty { get; set; }
    public int? AdmissionYear { get; set; }
    public bool? IsDeleted { get; set; } = false;
}

public class StudentFilter
{
    public int? GroupId { get; set; }
    public string? GroupName { get; set; }
    public string? FullName { get; set; }
    public bool? IsDeleted { get; set; } = false;
}

public class DisciplineFilter
{
    public DisciplineDirection? Direction { get; set; }
    public bool? IsDeleted { get; set; } = false;
}

public class PerformanceFilter
{
    public int? GroupId { get; set; }
    public int? StudentId { get; set; }
    public int? DisciplineId { get; set; }
    [Range(1900, 2200)]
    public int? AcademicYear { get; set; }
}

public class GroupInput
{
    [Required, StringLength(30), RegularExpression(GroupNameValidator.Pattern)]
    public string GroupName { get; set; } = "";
    [Required, StringLength(120)]
    public string Specialty { get; set; } = "";
    [Range(1900, 2200)]
    public int AdmissionYear { get; set; }
}

public class StudentInput
{
    [Required, StringLength(120)]
    public string FirstName { get; set; } = "";
    [Required, StringLength(120)]
    public string LastName { get; set; } = "";
    [StringLength(120)]
    public string? MiddleName { get; set; }
    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }
}

public class DisciplineInput
{
    [Required, StringLength(120)]
    public string Name { get; set; } = "";
    [EnumDataType(typeof(DisciplineDirection))]
    public DisciplineDirection Direction { get; set; }
}

public class GradeInput
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }
    [Range(1, int.MaxValue)]
    public int DisciplineId { get; set; }
    [Range(1900, 2200)]
    public int AcademicYear { get; set; }
    [Range(2, 5)]
    public int Value { get; set; }
}

public class CreditInput
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }
    [Range(1, int.MaxValue)]
    public int DisciplineId { get; set; }
    [Range(1900, 2200)]
    public int AcademicYear { get; set; }
    [Required]
    public bool? Passed { get; set; }
}

public record GroupDto(int Id, string GroupName, string Specialty, int AdmissionYear, bool IsDeleted);
public record StudentDto(int Id, string FirstName, string LastName, string? MiddleName, int GroupId, string GroupName, bool IsDeleted);
public record DisciplineDto(int Id, string Name, DisciplineDirection Direction, bool IsDeleted);
public record GradeDto(int Id, int StudentId, int DisciplineId, int AcademicYear, int Value);
public record CreditDto(int Id, int StudentId, int DisciplineId, int AcademicYear, bool Passed);
public record AverageGradeDto(int Count, double? Average);

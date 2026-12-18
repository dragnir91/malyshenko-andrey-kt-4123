using System.ComponentModel.DataAnnotations;

namespace MalyshenkoAndreyKt4123.Contracts;

public static class GroupNameValidator
{
    public const string Pattern = @"\A\p{L}{2,6}-[0-9]{2}-[0-9]{2}\z";
    public static bool IsValid(string? name) =>
        name is not null && System.Text.RegularExpressions.Regex.IsMatch(name, Pattern);
}

public static class SpecialityCodeValidator
{
    public const string Pattern = @"\A[0-9]{2}\.[0-9]{2}\.[0-9]{2}\z";
    public static bool IsValid(string? code) =>
        code is not null && System.Text.RegularExpressions.Regex.IsMatch(code, Pattern);
}

public class SpecialityFilter
{
    public string? Title { get; set; }
    public string? Code { get; set; }
}

public class GroupFilter
{
    public int? SpecialityId { get; set; }
    public int? Course { get; set; }
    public string? Name { get; set; }
    public bool? IsDeleted { get; set; } = false;
}

public class StudentFilter
{
    public int? GroupId { get; set; }
    public string? GroupName { get; set; }
    public string? FullName { get; set; }
    public bool? IsDeleted { get; set; } = false;
}

public class StudentGradesFilter
{
    [Required, StringLength(241)]
    public string FullName { get; set; } = "";
}

public class DisciplineFilter
{
    public string? Name { get; set; }
    public bool? IsDeleted { get; set; } = false;
}

public class PerformanceFilter
{
    public int? GroupId { get; set; }
    public int? StudentId { get; set; }
    public int? DisciplineId { get; set; }
    public int? SpecialityId { get; set; }
    public int? Course { get; set; }
}

public class SpecialityInput
{
    [Required, StringLength(120)]
    public string Title { get; set; } = "";
    [Required, StringLength(30), RegularExpression(SpecialityCodeValidator.Pattern)]
    public string Code { get; set; } = "";
}

public class GroupInput
{
    [Required, StringLength(30), RegularExpression(GroupNameValidator.Pattern)]
    public string Name { get; set; } = "";
    [Range(1, int.MaxValue)]
    public int Course { get; set; }
    [Range(1, int.MaxValue)]
    public int SpecialityId { get; set; }
}

public class StudentInput
{
    [Required, StringLength(120)]
    public string FirstName { get; set; } = "";
    [Required, StringLength(120)]
    public string LastName { get; set; } = "";
    [Range(1, int.MaxValue)]
    public int GroupId { get; set; }
}

public class DisciplineInput
{
    [Required, StringLength(120)]
    public string Name { get; set; } = "";
}

public class GradeInput
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }
    [Range(1, int.MaxValue)]
    public int DisciplineId { get; set; }
    [Range(2, 5)]
    public int Value { get; set; }
}

public record SpecialityDto(int SpecialityId, string Title, string Code);
public record GroupDto(int GroupId, string Name, int Course, int SpecialityId, bool IsDeleted);
public record StudentDto(int StudentId, string FirstName, string LastName, int GroupId, string GroupName, bool IsDeleted);
public record DisciplineDto(int DisciplineId, string Name, bool IsDeleted);
public record GradeDto(int GradeId, int Value, int StudentId, int DisciplineId);
public record AverageGradeDto(int Count, double? Average);

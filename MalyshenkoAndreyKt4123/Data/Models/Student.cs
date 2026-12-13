namespace MalyshenkoAndreyKt4123.Data.Models;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public bool IsDeleted { get; set; }
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public ICollection<Credit> Credits { get; set; } = new List<Credit>();
}

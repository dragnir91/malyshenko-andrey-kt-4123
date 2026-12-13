namespace MalyshenkoAndreyKt4123.Data.Models;

public enum DisciplineDirection
{
    Humanities = 1,
    Technical = 2
}

public class Discipline
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DisciplineDirection Direction { get; set; }
    public bool IsDeleted { get; set; }
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public ICollection<Credit> Credits { get; set; } = new List<Credit>();
}

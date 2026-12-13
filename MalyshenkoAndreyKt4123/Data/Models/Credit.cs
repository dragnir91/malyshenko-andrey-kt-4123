namespace MalyshenkoAndreyKt4123.Data.Models;

public class Credit
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int DisciplineId { get; set; }
    public Discipline Discipline { get; set; } = null!;
    public int AcademicYear { get; set; }
    public bool Passed { get; set; }
}

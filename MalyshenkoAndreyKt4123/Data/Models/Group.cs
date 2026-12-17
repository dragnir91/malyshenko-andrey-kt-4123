namespace MalyshenkoAndreyKt4123.Data.Models;

public class Group
{
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Course { get; set; }
    public int SpecialityId { get; set; }
    public Speciality Speciality { get; set; } = null!;
    public bool IsDeleted { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
}

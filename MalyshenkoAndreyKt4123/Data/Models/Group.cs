namespace MalyshenkoAndreyKt4123.Data.Models;

public class Group
{
    public int Id { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public int AdmissionYear { get; set; }
    public bool IsDeleted { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
}

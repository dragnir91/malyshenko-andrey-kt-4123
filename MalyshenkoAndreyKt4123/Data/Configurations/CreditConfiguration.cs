using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class CreditConfiguration : IEntityTypeConfiguration<Credit>
{
    public void Configure(EntityTypeBuilder<Credit> b)
    {
        b.ToTable("Credits", t => t.HasCheckConstraint("CK_Credits_AcademicYear", "\"AcademicYear\" BETWEEN 1900 AND 2200"));
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.StudentId, x.DisciplineId, x.AcademicYear }).IsUnique();
        b.HasOne(x => x.Student).WithMany(x => x.Credits).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Discipline).WithMany(x => x.Credits).HasForeignKey(x => x.DisciplineId).OnDelete(DeleteBehavior.Cascade);
    }
}

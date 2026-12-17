using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public void Configure(EntityTypeBuilder<Grade> b)
    {
        b.ToTable("Grades", t => t.HasCheckConstraint("CK_Grades_Value", "\"Value\" BETWEEN 2 AND 5"));
        b.HasKey(x => x.GradeId);
        b.HasOne(x => x.Student).WithMany(x => x.Grades).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Discipline).WithMany(x => x.Grades).HasForeignKey(x => x.DisciplineId).OnDelete(DeleteBehavior.Restrict);
    }
}

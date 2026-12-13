using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.ToTable("Students");
        b.HasKey(x => x.Id);
        b.Property(x => x.FirstName).RequiredText();
        b.Property(x => x.LastName).RequiredText();
        b.Property(x => x.MiddleName).HasMaxLength(120);
        b.HasIndex(x => new { x.LastName, x.FirstName });
        b.HasOne(x => x.Group).WithMany(x => x.Students).HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Cascade);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class DisciplineConfiguration : IEntityTypeConfiguration<Discipline>
{
    public void Configure(EntityTypeBuilder<Discipline> b)
    {
        b.ToTable("Disciplines", t => t.HasCheckConstraint("CK_Disciplines_Direction", "\"Direction\" IN (1, 2)"));
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).RequiredText();
        b.HasIndex(x => x.Name).IsUnique();
        b.HasIndex(x => new { x.Direction, x.IsDeleted });
    }
}

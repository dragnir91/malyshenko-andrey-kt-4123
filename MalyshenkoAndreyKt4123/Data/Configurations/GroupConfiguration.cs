using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> b)
    {
        b.ToTable("Groups", t => t.HasCheckConstraint("CK_Groups_AdmissionYear", "\"AdmissionYear\" BETWEEN 1900 AND 2200"));
        b.HasKey(x => x.Id);
        b.Property(x => x.GroupName).RequiredText(30);
        b.Property(x => x.Specialty).RequiredText();
        b.HasIndex(x => x.GroupName).IsUnique();
        b.HasIndex(x => new { x.Specialty, x.AdmissionYear, x.IsDeleted });
    }
}

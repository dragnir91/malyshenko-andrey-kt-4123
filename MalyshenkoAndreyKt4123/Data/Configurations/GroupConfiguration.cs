using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> b)
    {
        b.ToTable("Groups", t => t.HasCheckConstraint("CK_Groups_Course", "\"Course\" > 0"));
        b.HasKey(x => x.GroupId);
        b.Property(x => x.Name).RequiredText(30);
        b.HasOne(x => x.Speciality).WithMany(x => x.Groups).HasForeignKey(x => x.SpecialityId).OnDelete(DeleteBehavior.Restrict);
    }
}

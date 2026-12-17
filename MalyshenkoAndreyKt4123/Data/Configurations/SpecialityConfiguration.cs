using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MalyshenkoAndreyKt4123.Data.Models;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

public class SpecialityConfiguration : IEntityTypeConfiguration<Speciality>
{
    public void Configure(EntityTypeBuilder<Speciality> b)
    {
        b.ToTable("Specialitys");
        b.HasKey(x => x.SpecialityId);
        b.Property(x => x.Title).RequiredText();
        b.Property(x => x.Code).RequiredText(30);
    }
}

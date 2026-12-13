using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MalyshenkoAndreyKt4123.Data.Configurations;

internal static class ConfigurationHelper
{
    public static PropertyBuilder<string> RequiredText(this PropertyBuilder<string> property, int maxLength = 120)
        => property.IsRequired().HasMaxLength(maxLength);
}

using MalyshenkoAndreyKt4123.Contracts;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class GroupNameTests
{
    // Проверяет, что названия групп с допустимым форматом принимаются.
    [Theory]
    [InlineData("KT-41-23")]
    [InlineData("КТ-41-23")]
    [InlineData("ИТ-31-26")]
    public void IsValid_ValidName_ReturnsTrue(string name) =>
        Assert.True(GroupNameValidator.IsValid(name));

    // Проверяет, что пустые названия и названия с неправильным форматом отклоняются.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("KT4123")]
    [InlineData("KT-4-23")]
    [InlineData("KT-41-2023")]
    [InlineData("123-41-23")]
    [InlineData("KT-41-23\n")]
    public void IsValid_InvalidName_ReturnsFalse(string? name) =>
        Assert.False(GroupNameValidator.IsValid(name));
}

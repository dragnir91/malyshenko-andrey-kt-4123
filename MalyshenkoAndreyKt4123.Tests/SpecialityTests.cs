using System.ComponentModel.DataAnnotations;
using MalyshenkoAndreyKt4123.Contracts;
using Xunit;

namespace MalyshenkoAndreyKt4123.Tests;

public class SpecialityTests
{
    // Проверяет, что коды специальностей из трёх пар цифр, разделённых точками, принимаются.
    [Theory]
    [InlineData("09.03.04")]
    [InlineData("09.03.01")]
    public void IsValid_ValidCode_ReturnsTrue(string code)
    {
        Assert.True(SpecialityCodeValidator.IsValid(code));
        Assert.True(IsValidInput(code));
    }

    // Проверяет, что пустые коды и коды с неправильным форматом отклоняются.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("9.03.04")]
    [InlineData("09-03-04")]
    [InlineData("09.03.AB")]
    [InlineData("09.03.004")]
    [InlineData("09.03.04 ")]
    [InlineData("09.03.04\n")]
    public void IsValid_InvalidCode_ReturnsFalse(string? code)
    {
        Assert.False(SpecialityCodeValidator.IsValid(code));
        Assert.False(IsValidInput(code));
    }

    private static bool IsValidInput(string? code)
    {
        var input = new SpecialityInput { Title = "Информатика", Code = code! };
        return Validator.TryValidateObject(input, new ValidationContext(input), null, true);
    }
}

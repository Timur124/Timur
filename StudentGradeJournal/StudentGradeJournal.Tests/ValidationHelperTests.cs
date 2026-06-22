using StudentGradeJournal.Helpers;

namespace StudentGradeJournal.Tests;

public class ValidationHelperTests
{
    [Fact]
    public void ValidateInput_ValidData_ReturnsTrue()
    {
        var result = ValidationHelper.ValidateInput("Math", "5", DateTime.Today, out int value, out string error);

        Assert.True(result);
        Assert.Equal(5, value);
        Assert.Empty(error);
    }

    [Fact]
    public void ValidateInput_EmptySubject_ReturnsFalse()
    {
        var result = ValidationHelper.ValidateInput("", "5", DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("Предмет", error);
    }

    [Fact]
    public void ValidateInput_WhitespaceSubject_ReturnsFalse()
    {
        var result = ValidationHelper.ValidateInput("   ", "4", DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("Предмет", error);
    }

    [Fact]
    public void ValidateInput_NullSubject_ReturnsFalse()
    {
        var result = ValidationHelper.ValidateInput(null!, "3", DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("Предмет", error);
    }

    [Fact]
    public void ValidateInput_NonNumericValue_ReturnsFalse()
    {
        var result = ValidationHelper.ValidateInput("Math", "abc", DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("целое число", error);
    }

    [Fact]
    public void ValidateInput_EmptyValue_ReturnsFalse()
    {
        var result = ValidationHelper.ValidateInput("Math", "", DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("целое число", error);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("6")]
    [InlineData("10")]
    public void ValidateInput_ValueOutOfRange_ReturnsFalse(string valueText)
    {
        var result = ValidationHelper.ValidateInput("Math", valueText, DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("от 2 до 5", error);
    }

    [Theory]
    [InlineData("2")]
    [InlineData("3")]
    [InlineData("4")]
    [InlineData("5")]
    public void ValidateInput_ValueInRange_ReturnsTrue(string valueText)
    {
        var result = ValidationHelper.ValidateInput("Math", valueText, DateTime.Today, out int value, out string error);

        Assert.True(result);
        Assert.Equal(int.Parse(valueText), value);
        Assert.Empty(error);
    }

    [Fact]
    public void ValidateInput_FutureDate_ReturnsFalse()
    {
        var futureDate = DateTime.Today.AddDays(1);

        var result = ValidationHelper.ValidateInput("Math", "5", futureDate, out int value, out string error);

        Assert.False(result);
        Assert.Contains("будущего", error);
    }

    [Fact]
    public void ValidateInput_TodayDate_ReturnsTrue()
    {
        var result = ValidationHelper.ValidateInput("Math", "5", DateTime.Today, out int value, out string error);

        Assert.True(result);
    }

    [Fact]
    public void ValidateInput_PastDate_ReturnsTrue()
    {
        var pastDate = DateTime.Today.AddDays(-30);

        var result = ValidationHelper.ValidateInput("Math", "4", pastDate, out int value, out string error);

        Assert.True(result);
    }

    [Fact]
    public void ValidateInput_ValidationOrder_SubjectCheckedFirst()
    {
        // Both subject and value are invalid, but subject should be checked first
        var result = ValidationHelper.ValidateInput("", "abc", DateTime.Today.AddDays(1), out int value, out string error);

        Assert.False(result);
        Assert.Contains("Предмет", error);
    }

    [Fact]
    public void ValidateInput_ValidationOrder_ValueCheckedBeforeDate()
    {
        // Value and date are both invalid, but value parsing should be checked first
        var result = ValidationHelper.ValidateInput("Math", "abc", DateTime.Today.AddDays(1), out int value, out string error);

        Assert.False(result);
        Assert.Contains("целое число", error);
    }

    [Fact]
    public void ValidateInput_DecimalValue_ReturnsFalse()
    {
        var result = ValidationHelper.ValidateInput("Math", "4.5", DateTime.Today, out int value, out string error);

        Assert.False(result);
        Assert.Contains("целое число", error);
    }
}

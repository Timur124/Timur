using StudentGradeJournal.Models;

namespace StudentGradeJournal.Tests;

public class GradeModelTests
{
    [Fact]
    public void Grade_DefaultProperties_HaveExpectedDefaults()
    {
        var grade = new Grade();

        Assert.Equal(string.Empty, grade.Subject);
        Assert.Equal(0, grade.Value);
        Assert.Equal(default(DateTime), grade.Date);
        Assert.Equal(string.Empty, grade.Comment);
    }

    [Fact]
    public void Grade_SetProperties_ReturnsSetValues()
    {
        var date = new DateTime(2024, 3, 15);
        var grade = new Grade
        {
            Subject = "Mathematics",
            Value = 5,
            Date = date,
            Comment = "Excellent work"
        };

        Assert.Equal("Mathematics", grade.Subject);
        Assert.Equal(5, grade.Value);
        Assert.Equal(date, grade.Date);
        Assert.Equal("Excellent work", grade.Comment);
    }

    [Fact]
    public void Grade_ModifyProperties_ReflectsChanges()
    {
        var grade = new Grade { Subject = "Math", Value = 4, Date = DateTime.Today, Comment = "Good" };

        grade.Subject = "Physics";
        grade.Value = 5;
        grade.Comment = "Perfect";

        Assert.Equal("Physics", grade.Subject);
        Assert.Equal(5, grade.Value);
        Assert.Equal("Perfect", grade.Comment);
    }

    [Fact]
    public void Grade_SubjectCanBeSetToAnyString()
    {
        var grade = new Grade();

        grade.Subject = "Информатика";

        Assert.Equal("Информатика", grade.Subject);
    }

    [Fact]
    public void Grade_ValueCanBeSetToAnyInt()
    {
        var grade = new Grade();

        grade.Value = 2;
        Assert.Equal(2, grade.Value);

        grade.Value = 5;
        Assert.Equal(5, grade.Value);
    }

    [Fact]
    public void Grade_DateCanBeSetToAnyDateTime()
    {
        var grade = new Grade();
        var specificDate = new DateTime(2023, 12, 25, 10, 30, 0);

        grade.Date = specificDate;

        Assert.Equal(specificDate, grade.Date);
    }
}

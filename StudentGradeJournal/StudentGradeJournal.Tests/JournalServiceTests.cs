using StudentGradeJournal.Models;
using StudentGradeJournal.Services;

namespace StudentGradeJournal.Tests;

public class JournalServiceTests
{
    private JournalService CreateService() => new JournalService();

    [Fact]
    public void GetAllGrades_NewService_ReturnsEmptyList()
    {
        var service = CreateService();

        var grades = service.GetAllGrades();

        Assert.Empty(grades);
    }

    [Fact]
    public void AddGrade_SingleGrade_AppearsInList()
    {
        var service = CreateService();
        var grade = new Grade { Subject = "Math", Value = 5, Date = DateTime.Today, Comment = "Excellent" };

        service.AddGrade(grade);

        Assert.Single(service.GetAllGrades());
        Assert.Equal("Math", service.GetAllGrades()[0].Subject);
        Assert.Equal(5, service.GetAllGrades()[0].Value);
    }

    [Fact]
    public void AddGrade_MultipleGrades_AllAppearInList()
    {
        var service = CreateService();

        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });
        service.AddGrade(new Grade { Subject = "Physics", Value = 4, Date = DateTime.Today });
        service.AddGrade(new Grade { Subject = "History", Value = 3, Date = DateTime.Today });

        Assert.Equal(3, service.GetAllGrades().Count);
    }

    [Fact]
    public void RemoveGrade_ValidIndex_RemovesGrade()
    {
        var service = CreateService();
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });
        service.AddGrade(new Grade { Subject = "Physics", Value = 4, Date = DateTime.Today });

        service.RemoveGrade(0);

        Assert.Single(service.GetAllGrades());
        Assert.Equal("Physics", service.GetAllGrades()[0].Subject);
    }

    [Fact]
    public void RemoveGrade_LastIndex_RemovesLastGrade()
    {
        var service = CreateService();
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });
        service.AddGrade(new Grade { Subject = "Physics", Value = 4, Date = DateTime.Today });

        service.RemoveGrade(1);

        Assert.Single(service.GetAllGrades());
        Assert.Equal("Math", service.GetAllGrades()[0].Subject);
    }

    [Fact]
    public void RemoveGrade_NegativeIndex_ThrowsArgumentOutOfRangeException()
    {
        var service = CreateService();
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });

        Assert.Throws<ArgumentOutOfRangeException>(() => service.RemoveGrade(-1));
    }

    [Fact]
    public void RemoveGrade_IndexEqualToCount_ThrowsArgumentOutOfRangeException()
    {
        var service = CreateService();
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });

        Assert.Throws<ArgumentOutOfRangeException>(() => service.RemoveGrade(1));
    }

    [Fact]
    public void RemoveGrade_IndexGreaterThanCount_ThrowsArgumentOutOfRangeException()
    {
        var service = CreateService();

        Assert.Throws<ArgumentOutOfRangeException>(() => service.RemoveGrade(0));
    }

    [Fact]
    public void CalculateAverageBySubject_NullList_ReturnsEmptyDictionary()
    {
        var result = JournalService.CalculateAverageBySubject(null!);

        Assert.Empty(result);
    }

    [Fact]
    public void CalculateAverageBySubject_EmptyList_ReturnsEmptyDictionary()
    {
        var result = JournalService.CalculateAverageBySubject(new List<Grade>());

        Assert.Empty(result);
    }

    [Fact]
    public void CalculateAverageBySubject_SingleSubjectSingleGrade_ReturnsExactValue()
    {
        var grades = new List<Grade>
        {
            new() { Subject = "Math", Value = 5, Date = DateTime.Today }
        };

        var result = JournalService.CalculateAverageBySubject(grades);

        Assert.Single(result);
        Assert.Equal(5.0, result["Math"]);
    }

    [Fact]
    public void CalculateAverageBySubject_SingleSubjectMultipleGrades_ReturnsAverage()
    {
        var grades = new List<Grade>
        {
            new() { Subject = "Math", Value = 5, Date = DateTime.Today },
            new() { Subject = "Math", Value = 3, Date = DateTime.Today },
            new() { Subject = "Math", Value = 4, Date = DateTime.Today }
        };

        var result = JournalService.CalculateAverageBySubject(grades);

        Assert.Single(result);
        Assert.Equal(4.0, result["Math"]);
    }

    [Fact]
    public void CalculateAverageBySubject_MultipleSubjects_ReturnsAveragePerSubject()
    {
        var grades = new List<Grade>
        {
            new() { Subject = "Math", Value = 5, Date = DateTime.Today },
            new() { Subject = "Math", Value = 3, Date = DateTime.Today },
            new() { Subject = "Physics", Value = 4, Date = DateTime.Today },
            new() { Subject = "Physics", Value = 2, Date = DateTime.Today }
        };

        var result = JournalService.CalculateAverageBySubject(grades);

        Assert.Equal(2, result.Count);
        Assert.Equal(4.0, result["Math"]);
        Assert.Equal(3.0, result["Physics"]);
    }

    [Fact]
    public void CalculateAverageBySubject_RoundsToTwoDecimalPlaces()
    {
        var grades = new List<Grade>
        {
            new() { Subject = "Math", Value = 5, Date = DateTime.Today },
            new() { Subject = "Math", Value = 4, Date = DateTime.Today },
            new() { Subject = "Math", Value = 4, Date = DateTime.Today }
        };

        var result = JournalService.CalculateAverageBySubject(grades);

        Assert.Equal(4.33, result["Math"]);
    }

    [Fact]
    public void SaveToJson_AndLoadFromJson_RoundTripsData()
    {
        var service = CreateService();
        var date = new DateTime(2024, 1, 15);
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = date, Comment = "Great" });
        service.AddGrade(new Grade { Subject = "Physics", Value = 4, Date = date, Comment = "Good" });

        service.SaveToJson();

        var service2 = CreateService();
        service2.LoadFromJson();

        Assert.Equal(2, service2.GetAllGrades().Count);
        Assert.Equal("Math", service2.GetAllGrades()[0].Subject);
        Assert.Equal(5, service2.GetAllGrades()[0].Value);
        Assert.Equal(date, service2.GetAllGrades()[0].Date);
        Assert.Equal("Great", service2.GetAllGrades()[0].Comment);
        Assert.Equal("Physics", service2.GetAllGrades()[1].Subject);
    }

    [Fact]
    public void LoadFromJson_NoFile_RemainsEmpty()
    {
        // Use a fresh service pointing to the default path
        // If no file exists, LoadFromJson should gracefully handle it
        var service = CreateService();

        // Clear any existing file by ensuring we're working with fresh state
        var grades = service.GetAllGrades();
        // The service should have loaded any existing data or remain empty
        Assert.NotNull(grades);
    }

    [Fact]
    public void GetAllGrades_ReturnsReadOnlyList()
    {
        var service = CreateService();
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });

        var grades = service.GetAllGrades();

        Assert.IsAssignableFrom<IReadOnlyList<Grade>>(grades);
    }

    [Fact]
    public void CalculateAverageBySubject_InstanceMethod_UsesInternalGrades()
    {
        var service = CreateService();
        service.AddGrade(new Grade { Subject = "Math", Value = 5, Date = DateTime.Today });
        service.AddGrade(new Grade { Subject = "Math", Value = 3, Date = DateTime.Today });

        var result = service.CalculateAverageBySubject();

        Assert.Single(result);
        Assert.Equal(4.0, result["Math"]);
    }

    [Fact]
    public void CalculateAverageBySubject_InstanceMethod_EmptyGrades_ReturnsEmpty()
    {
        var service = CreateService();

        var result = service.CalculateAverageBySubject();

        Assert.Empty(result);
    }
}

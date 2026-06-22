namespace StudentGradeJournal.Models;

public class Grade
{
    public string Subject { get; set; } = string.Empty;
    public int Value { get; set; }
    public DateTime Date { get; set; }
    public string Comment { get; set; } = string.Empty;
}

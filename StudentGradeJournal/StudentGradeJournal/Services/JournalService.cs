using System.Text.Json;
using StudentGradeJournal.Models;

namespace StudentGradeJournal.Services;

public class JournalService
{
    private readonly List<Grade> _grades = new();
    private readonly string _filePath;

    public JournalService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudentGradeJournal");

        try
        {
            Directory.CreateDirectory(appDataPath);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            throw new InvalidOperationException(
                $"Не удалось создать каталог данных приложения: {appDataPath}", ex);
        }

        _filePath = Path.Combine(appDataPath, "grades.json");
    }

    public IReadOnlyList<Grade> GetAllGrades() => _grades.AsReadOnly();

    public void AddGrade(Grade grade)
    {
        if (grade == null)
            throw new ArgumentNullException(nameof(grade));

        _grades.Add(grade);
    }

    public void RemoveGrade(int index)
    {
        if (index < 0 || index >= _grades.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Некорректный индекс оценки.");

        _grades.RemoveAt(index);
    }

    public void SaveToJson()
    {
        try
        {
            var json = JsonSerializer.Serialize(_grades, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new IOException($"Нет доступа для записи файла: {_filePath}", ex);
        }
        catch (IOException ex)
        {
            throw new IOException($"Ошибка записи журнала в файл: {_filePath}", ex);
        }
    }

    public void LoadFromJson()
    {
        _grades.Clear();

        if (!File.Exists(_filePath))
            return;

        string json;
        try
        {
            json = File.ReadAllText(_filePath);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            throw new IOException($"Не удалось прочитать файл журнала: {_filePath}", ex);
        }

        List<Grade>? loaded;
        try
        {
            loaded = JsonSerializer.Deserialize<List<Grade>>(json);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "Файл журнала повреждён и не может быть прочитан. Переименуйте или удалите его для создания нового.", ex);
        }

        if (loaded != null)
            _grades.AddRange(loaded);
    }

    public Dictionary<string, double> CalculateAverageBySubject()
    {
        return CalculateAverageBySubject(_grades);
    }

    public static Dictionary<string, double> CalculateAverageBySubject(List<Grade> grades)
    {
        if (grades == null || grades.Count == 0)
            return new Dictionary<string, double>();

        return grades
            .GroupBy(g => g.Subject)
            .ToDictionary(
                group => group.Key,
                group => Math.Round(group.Average(g => g.Value), 2));
    }
}

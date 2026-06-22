using System.Text.Json;
using StudentGradeJournal.Helpers;
using StudentGradeJournal.Models;

namespace StudentGradeJournal.Services;

public class JournalService
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    private readonly List<Grade> _grades = new();
    private readonly string _filePath;

    public JournalService()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudentGradeJournal");

        Directory.CreateDirectory(appDataPath);
        _filePath = Path.Combine(appDataPath, "grades.json");
    }

    public IReadOnlyList<Grade> GetAllGrades() => _grades.AsReadOnly();

    public void AddGrade(Grade grade) => _grades.Add(grade);

    public void RemoveGrade(int index)
    {
        if (index < 0 || index >= _grades.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Некорректный индекс оценки.");

        _grades.RemoveAt(index);
    }

    public void SaveToJson()
    {
        var json = JsonSerializer.Serialize(_grades, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public void LoadFromJson()
    {
        _grades.Clear();

        if (!File.Exists(_filePath))
            return;

        try
        {
            var fileInfo = new FileInfo(_filePath);
            if (fileInfo.Length > MaxFileSizeBytes)
            {
                MessageBox.Show(
                    "Файл журнала слишком большой и не может быть загружен.\nБудет создан новый пустой журнал.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var json = File.ReadAllText(_filePath);
            var loaded = JsonSerializer.Deserialize<List<Grade>>(json);

            if (loaded != null)
            {
                int skipped = 0;
                foreach (var grade in loaded)
                {
                    if (ValidationHelper.ValidateGrade(grade, out _))
                        _grades.Add(grade);
                    else
                        skipped++;
                }

                if (skipped > 0)
                {
                    MessageBox.Show(
                        $"Пропущено {skipped} некорректных записей при загрузке журнала.",
                        "Предупреждение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }
        catch (JsonException)
        {
            MessageBox.Show(
                "Файл журнала повреждён и не может быть прочитан.\nБудет создан новый пустой журнал.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (IOException)
        {
            MessageBox.Show(
                "Не удалось прочитать файл журнала.\nБудет создан новый пустой журнал.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(
                "Нет доступа к файлу журнала.\nБудет создан новый пустой журнал.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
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

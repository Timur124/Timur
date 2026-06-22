using StudentGradeJournal.Services;

namespace StudentGradeJournal.Forms;

public partial class AverageForm : Form
{
    private readonly JournalService _service;

    public AverageForm(JournalService service)
    {
        _service = service;
        InitializeComponent();
        CalculateAndDisplay();
    }

    private void CalculateAndDisplay()
    {
        var grades = _service.GetAllGrades().ToList();
        var averages = JournalService.CalculateAverageBySubject(grades);

        dgvAverage.Rows.Clear();

        foreach (var entry in averages.OrderBy(e => e.Key))
        {
            dgvAverage.Rows.Add(entry.Key, entry.Value);
        }

        if (averages.Count == 0)
        {
            lblInfo.Text = "Нет оценок для расчёта среднего балла.";
        }
        else
        {
            lblInfo.Text = $"Рассчитано по {grades.Count} оценкам в {averages.Count} предметах.";
        }
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        Close();
    }
}

using StudentGradeJournal.Services;

namespace StudentGradeJournal.Forms;

public partial class MainForm : Form
{
    private readonly JournalService _service = new();

    public MainForm()
    {
        InitializeComponent();

        try
        {
            _service.LoadFromJson();
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException)
        {
            MessageBox.Show(
                $"Не удалось загрузить журнал: {ex.Message}\nБудет создан новый пустой журнал.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void btnGrades_Click(object sender, EventArgs e)
    {
        var gradesForm = new GradesForm(_service);
        gradesForm.ShowDialog();
    }

    private void btnAverage_Click(object sender, EventArgs e)
    {
        var averageForm = new AverageForm(_service);
        averageForm.ShowDialog();
    }

    private void btnSettings_Click(object sender, EventArgs e)
    {
        var settingsForm = new SettingsForm();
        settingsForm.ShowDialog();
    }
}

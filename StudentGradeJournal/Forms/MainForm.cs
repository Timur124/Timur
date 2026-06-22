using StudentGradeJournal.Services;

namespace StudentGradeJournal.Forms;

public partial class MainForm : BaseForm
{
    private readonly JournalService _service = new();

    public MainForm()
    {
        InitializeComponent();
        _service.LoadFromJson();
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

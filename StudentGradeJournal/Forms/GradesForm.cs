using System.ComponentModel;
using StudentGradeJournal.Models;
using StudentGradeJournal.Services;

namespace StudentGradeJournal.Forms;

public partial class GradesForm : BaseForm
{
    private readonly JournalService _service;
    private BindingList<Grade> _bindingList = new();

    public GradesForm(JournalService service)
    {
        _service = service;
        InitializeComponent();
        LoadDataToGrid();
    }

    private void LoadDataToGrid()
    {
        _bindingList = new BindingList<Grade>(_service.GetAllGrades().ToList());
        dgvGrades.DataSource = _bindingList;
        btnDelete.Enabled = false;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidationHelper.ValidateInput(
                txtSubject.Text,
                txtValue.Text,
                dtpDate.Value,
                out int value,
                out string errorMessage))
        {
            MessageBoxHelper.ShowValidationError(errorMessage);
            return;
        }

        var grade = new Grade
        {
            Subject = txtSubject.Text.Trim(),
            Value = value,
            Date = dtpDate.Value.Date,
            Comment = txtComment.Text.Trim()
        };

        _service.AddGrade(grade);
        _bindingList.Add(grade);

        txtSubject.Clear();
        txtValue.Clear();
        txtComment.Clear();
        dtpDate.Value = DateTime.Today;
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvGrades.CurrentRow == null || dgvGrades.CurrentRow.Index < 0)
            return;

        int index = dgvGrades.CurrentRow.Index;

        try
        {
            _service.RemoveGrade(index);
            _bindingList.RemoveAt(index);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            MessageBoxHelper.ShowError(ex.Message);
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        _service.SaveToJson();
        MessageBoxHelper.ShowSuccess("Журнал успешно сохранен!");
    }

    private void dgvGrades_SelectionChanged(object sender, EventArgs e)
    {
        btnDelete.Enabled = dgvGrades.CurrentRow != null && dgvGrades.CurrentRow.Index >= 0;
    }
}

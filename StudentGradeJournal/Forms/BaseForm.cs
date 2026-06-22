using System.ComponentModel;

namespace StudentGradeJournal.Forms;

public class BaseForm : Form
{
    protected IContainer? components;

    protected void NavigateBack(object sender, EventArgs e)
    {
        Close();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();
        base.Dispose(disposing);
    }
}

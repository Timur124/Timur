// Minimal shim for Windows Forms types used in JournalService.
// This allows the source to compile on non-Windows platforms for testing.
namespace System.Windows.Forms;

public enum MessageBoxButtons { OK }
public enum MessageBoxIcon { Warning }
public enum DialogResult { OK }

public static class MessageBox
{
    public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
    {
        return DialogResult.OK;
    }
}

namespace StudentGradeJournal.Helpers;

public static class MessageBoxHelper
{
    public static void ShowValidationError(string message)
    {
        MessageBox.Show(message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void ShowError(string message)
    {
        MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void ShowSuccess(string message)
    {
        MessageBox.Show(message, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void ShowWarning(string message)
    {
        MessageBox.Show(message, "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

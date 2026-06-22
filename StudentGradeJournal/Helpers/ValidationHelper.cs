namespace StudentGradeJournal.Helpers;

public static class ValidationHelper
{
    public static bool ValidateInput(string subject, string valueText, DateTime date, out int value, out string errorMessage)
    {
        value = 0;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(subject))
        {
            errorMessage = "Поле «Предмет» не может быть пустым.";
            return false;
        }

        if (!int.TryParse(valueText, out value))
        {
            errorMessage = "Поле «Оценка» должно содержать целое число.";
            return false;
        }

        if (value < 2 || value > 5)
        {
            errorMessage = "Оценка должна быть в диапазоне от 2 до 5.";
            return false;
        }

        if (date.Date > DateTime.Today)
        {
            errorMessage = "Дата не может быть из будущего.";
            return false;
        }

        return true;
    }
}

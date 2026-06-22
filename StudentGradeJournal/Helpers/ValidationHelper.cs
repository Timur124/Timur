namespace StudentGradeJournal.Helpers;

public static class ValidationHelper
{
    public const int MaxSubjectLength = 100;
    public const int MaxCommentLength = 500;

    public static bool ValidateInput(string subject, string valueText, DateTime date, string comment, out int value, out string errorMessage)
    {
        value = 0;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(subject))
        {
            errorMessage = "Поле «Предмет» не может быть пустым.";
            return false;
        }

        if (subject.Trim().Length > MaxSubjectLength)
        {
            errorMessage = $"Поле «Предмет» не может превышать {MaxSubjectLength} символов.";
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

        if (comment != null && comment.Trim().Length > MaxCommentLength)
        {
            errorMessage = $"Комментарий не может превышать {MaxCommentLength} символов.";
            return false;
        }

        return true;
    }

    public static bool ValidateGrade(Models.Grade grade, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(grade.Subject))
        {
            errorMessage = "Загруженная оценка содержит пустой предмет.";
            return false;
        }

        if (grade.Subject.Length > MaxSubjectLength)
        {
            errorMessage = $"Загруженная оценка содержит предмет длиннее {MaxSubjectLength} символов.";
            return false;
        }

        if (grade.Value < 2 || grade.Value > 5)
        {
            errorMessage = $"Загруженная оценка содержит недопустимое значение: {grade.Value}.";
            return false;
        }

        if (grade.Comment != null && grade.Comment.Length > MaxCommentLength)
        {
            errorMessage = $"Загруженная оценка содержит комментарий длиннее {MaxCommentLength} символов.";
            return false;
        }

        return true;
    }
}

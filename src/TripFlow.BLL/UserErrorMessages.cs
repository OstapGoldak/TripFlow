using System.Data.Common;

namespace TripFlow.BLL;

/// <summary>
/// Зрозумілі повідомлення для користувача про неочікувані помилки.
/// Технічні подробиці винятку (текст помилки SQL Server, шляхи до файлів) користувачу не показуються:
/// вони потрапляють лише в журнал, де їх записує ViewModel перед викликом цього методу.
/// </summary>
public static class UserErrorMessages
{
    public const string Database =
        "Немає зв'язку з базою даних. Перевірте, що запущено SQL Server LocalDB, і спробуйте ще раз.";

    public const string FileAccess =
        "Немає доступу до файлу або папки. Виберіть інше місце.";

    public const string FileReadWrite =
        "Не вдалося прочитати або записати файл. Перевірте, що його не відкрито в іншій програмі.";

    public const string Timeout =
        "Операція тривала задовго. Спробуйте ще раз.";

    public const string Unexpected =
        "Сталася неочікувана помилка. Подробиці записано в журнал.";

    /// <summary>
    /// Повертає повідомлення вигляду «Не вдалося зберегти подію. Немає зв'язку з базою даних…».
    /// </summary>
    /// <param name="action">Що не вдалося, наприклад «Не вдалося зберегти подію».</param>
    /// <param name="exception">Виняток, який уже записано в журнал.</param>
    public static string Describe(string action, Exception exception)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentNullException.ThrowIfNull(exception);

        return $"{action.Trim().TrimEnd('.')}. {Reason(exception)}";
    }

    private static string Reason(Exception exception)
    {
        // Помилка з async-коду може прийти загорнутою в AggregateException з одним вкладеним винятком
        if (exception is AggregateException { InnerExceptions.Count: 1 } aggregate)
        {
            exception = aggregate.InnerExceptions[0];
        }

        return exception switch
        {
            DbException => Database,
            UnauthorizedAccessException => FileAccess,
            IOException => FileReadWrite,
            TimeoutException => Timeout,
            _ => Unexpected
        };
    }
}

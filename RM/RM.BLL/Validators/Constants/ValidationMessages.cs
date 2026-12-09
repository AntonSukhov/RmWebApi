namespace RM.BLL.Validators.Constants;

/// <summary>
/// Централизованное хранилище сообщений для валидаторов.
/// </summary>
public class ValidationMessages
{
    /// <summary>
    /// Сообщение для проверки, что числовое значение строго больше нуля.
    /// </summary>
    public const string NotLessThanOne = "Значение поля '{PropertyName}' не должно быть меньше единицы.";

    /// <summary>
    /// Сообщение для проверки, что значение находится в допустимом диапазоне.
    /// </summary>
    public const string ValueOutOfRange =
        "Значение поля '{PropertyName}' должно быть в диапазоне от {From} до {To}.";

    /// <summary>
    /// Сообщение для проверки на непустое значение.
    /// </summary>
    public const string NotEmpty = "Значение поля '{PropertyName}' не может быть пустым.";

    /// <summary>
    /// Сообщение о нарушении допустимой длины строки.
    /// </summary>
    public const string LengthRange =
        "Значение поля '{PropertyName}' должно содержать от {MinLength} до {MaxLength} символов. " +
        "Введено: {TotalLength} символов.";

    /// <summary>
    /// Сообщение для проверки, что значение относится к допустимым значениям перечисления.
    /// </summary>
    public const string InvalidValue = "Значение поля '{PropertyName}' недопустимо.";

    /// <summary>
    /// Сообщение для проверки, что дата не находится в будущем.
    /// </summary>
    public const string DateInFuture = "Значение поля '{PropertyName}' не может быть в будущем.";

    /// <summary>
    /// Сообщение для проверки, что дата выдачи паспорта позже даты рождения.
    /// </summary>
    public const string DateBeforeBirthDate =
        "Значение поля '{PropertyName}' должно быть не раньше даты рождения.";
}


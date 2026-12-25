namespace RM.BLL.Abstractions.Errors;

/// <summary>
/// Коды ошибок.
/// </summary>
public static class ErrorCodes
{
    /// <summary>
    /// Ошибка валидации данных.
    /// </summary>
    /// <remarks>
    /// Возникает при нарушении правил проверки входных параметров.
    /// </remarks>
    public const string Validation = "validation";

    /// <summary>
    /// Ошибка отсутствия данных.
    /// </summary>
    /// <remarks>
    /// Возникает, если запрошенные данные не обнаружены.
    /// </remarks>
    public const string DataNotFound = "data_not_found";
    
    /// <summary>
    /// Ошибка конфликта данных.
    /// </summary>
    /// <remarks>
    /// Возникает при попытке создать запись, которая конфликтует с существующими данными 
    /// (например, нарушение уникальности).
    /// </remarks>
    public const string Conflict = "conflict";

    /// <summary>
    /// Ошибка нарушения бизнес-правила.
    /// </summary>
    /// <remarks>
    /// Возникает, когда запрос формально корректен, но выполнение операции
    /// запрещено бизнес-правилом (например, обновление записи без изменения её данных).
    /// </remarks>
    public const string BusinessRule = "business_rule";

    /// <summary>
    /// Ошибка конкурентного доступа.
    /// </summary>
    /// <remarks>
    /// Возникает при конфликте одновременных изменений данных.
    /// </remarks>
    public const string Concurrency = "concurrency";
    
    /// <summary>
    /// Общая внутренняя ошибка.
    /// </summary>
    /// <remarks>
    /// Используется, когда конкретная причина ошибки неизвестна или не требует детализации.
    /// </remarks>
    public const string Generic = "internal_error";
}

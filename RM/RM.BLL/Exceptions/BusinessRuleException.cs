using System;
using RM.BLL.Abstractions.Errors;

namespace RM.BLL.Exceptions;

/// <summary>
/// Исключение нарушения бизнес-правила.
/// </summary>
/// <remarks>
/// Исключение возникает, когда запрос формально корректен, но выполнение операции
/// запрещено бизнес-правилом (например, обновление записи без изменения её данных).
/// </remarks>
public class BusinessRuleException : Exception, IApiException
{
    /// <inheritdoc/>
    public string Code => ErrorCodes.BusinessRule;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="BusinessRuleException"/>.
    /// </summary>
    /// <param name="message">Сообщение, описывающее ошибку.</param>
    public BusinessRuleException(string message) : base(message) { }

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="BusinessRuleException"/>.
    /// </summary>
    /// <param name="message">Сообщение, описывающее ошибку.</param>
    /// <param name="innerException">Исключение, которое вызвало текущее исключение.</param>
    public BusinessRuleException(string message, Exception innerException)
        : base(message, innerException) { }
}
using System;

namespace RM.Api.DTOs.Responses;

/// <summary>
/// Ответ, представляющий вид работ.
/// </summary>
public class WorkTypeResponse
{
    /// <summary>
    /// Получает или задает ИД вида работ.
    /// </summary>
    /// <value>
    /// ИД вида работ.
    /// </value>
    public Guid Id { get; set; }

    /// <summary>
    /// Получает или задает название вида работ.
    /// </summary>
    /// <value>
    /// Название вида работ.
    /// </value>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает единицу работ для вида работ.
    /// </summary>
    /// <value>
    /// Единица работ для вида работ или <see langword="null"/>, если не задана.
    /// </value>
    public WorkUnitResponse? WorkUnit { get; set; }
}

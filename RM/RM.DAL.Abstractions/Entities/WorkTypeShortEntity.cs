using System;

namespace RM.DAL.Abstractions.Entities;

/// <summary>
/// Сущность сокращенного вида работ.
/// </summary>
public class WorkTypeShortEntity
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
    /// Получает или задает ИД единицы работ для вида работ.
    /// </summary>
    /// <value>
    /// ИД единицы работ для вида работ или <see langword="null"/>, если не задан.
    /// </value>
    public short? WorkUnitId { get; set; }

}

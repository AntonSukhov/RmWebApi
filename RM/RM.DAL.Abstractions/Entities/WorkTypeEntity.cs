using System;

namespace RM.DAL.Abstractions.Entities;

/// <summary>
/// Сущность вида работ.
/// </summary>
public class WorkTypeEntity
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

    /// <summary>
    /// Получает или задает единицу работ для вида работ.
    /// </summary>
    /// <value>
    /// Единица работ для вида работ или <see langword="null"/>, если не задана.
    /// </value>
    public WorkUnitEntity? WorkUnit { get; set; }

}


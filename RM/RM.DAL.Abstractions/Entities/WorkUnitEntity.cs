namespace RM.DAL.Abstractions.Entities;

/// <summary>
/// Сущность единицы работ.
/// </summary>
public class WorkUnitEntity
{
    /// <summary>
    /// Получает или задает ИД единицы работ.
    /// </summary>
    /// <value>
    /// ИД единицы работ.
    /// </value>
    public short Id { get; set; }

    /// <summary>
    /// Получает или задает название единицы работ.
    /// </summary>
    /// <value>
    /// Название единицы работ.
    /// </value>
    public string Name { get; set; } = string.Empty;
}


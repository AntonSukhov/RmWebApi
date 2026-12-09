namespace RM.BLL.Abstractions.Models;

/// <summary>
/// Модель создания вида работ.
/// </summary>
public class WorkTypeCreationModel
{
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

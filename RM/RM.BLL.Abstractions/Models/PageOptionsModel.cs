namespace RM.BLL.Abstractions.Models;

/// <summary>
/// Модель настроек страницы.
/// </summary>
public class PageOptionsModel
{
    /// <summary>
    /// Получает или задает порядковый номер страницы.
    /// </summary>
    /// <value>
    /// Порядковый номер страницы.
    /// </value>
    public int PageNumber { get; set; }

    /// <summary>
    /// Получает или задает количество элементов страницы.
    /// </summary>
    /// <value>
    /// Количество элементов страницы.
    /// </value>
    public int PageSize { get; set; }

}
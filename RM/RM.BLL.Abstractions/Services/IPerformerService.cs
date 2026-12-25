using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RM.BLL.Abstractions.Models;

namespace RM.BLL.Abstractions.Services
{
    /// <summary>
    /// Сервис исполнителей договоров.
    /// </summary>
    public interface IPerformerService
    {
        /// <summary>
        /// Предоставляет всех исполнителей договоров.
        /// </summary>
        /// <param name="pageOptions">Настройки страницы.</param>
        /// <returns>Исполнители договоров.</returns>
        Task<IReadOnlyCollection<PerformerModel>> GetAllAsync(
            PageOptionsModel? pageOptions = null);

        /// <summary>
        /// Предоставляет исполнителя договоров по ИД.
        /// </summary>
        /// <param name="performerId">ИД исполнителя договоров.</param>
        /// <returns>Исполнитель договоров.</returns>
        Task<PerformerModel?> GetByIdAsync(Guid performerId);

        /// <summary>
        /// Создаёт исполнителя договоров.
        /// </summary>
        /// <param name="performerCreationModel">Модель создания исполнителя договоров.</param>
        /// <returns>Идентификатор созданного исполнителя договоров.</returns>
        Task<Guid> CreateAsync(PerformerCreationModel performerCreationModel);

        /// <summary>
        /// Обновляет исполнителя договоров.
        /// </summary>
        /// <param name="performerUpdationModel">Модель обновления исполнителя договоров.</param>
        /// <returns>Идентификатор новой версии исполнителя договоров.</returns>
        Task<Guid> UpdateAsync(PerformerUpdationModel performerUpdationModel);

        /// <summary>
        /// Логически удаляет исполнителя договоров по ИД.
        /// </summary>
        /// <param name="performerId">ИД исполнителя договоров.</param>
        /// <param name="editor">Пользователь, выполнивший удаление.</param>
        Task DeleteAsync(Guid performerId, string editor);
    }
}
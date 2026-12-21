using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RM.BLL.Abstractions.Models;

namespace RM.BLL.Abstractions.Services;

/// <summary>
/// Сервис договоров ГПД.
/// </summary>
public interface IContractGpdService: IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Предоставляет договоры ГПД указанного исполнителя договоров.
    /// </summary>
    /// <param name="performerId">ИД исполнителя договоров.</param>
    /// <param name="pageOptions">Настройки страницы.</param>
    /// <returns>Договоры ГПД исполнителя договоров.</returns>
    Task<IReadOnlyCollection<ContractGpdModel>> GetByPerformerIdAsync(
        Guid performerId,
        PageOptionsModel? pageOptions = null);
}
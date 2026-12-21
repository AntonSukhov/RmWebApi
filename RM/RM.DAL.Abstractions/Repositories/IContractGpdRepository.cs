using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Infrastructure.Shared.Models;
using RM.DAL.Abstractions.Entities;

namespace RM.DAL.Abstractions.Repositories;

/// <summary>
/// Репозиторий договоров ГПД.
/// </summary>
public interface IContractGpdRepository: IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Предоставляет договоры ГПД указанного исполнителя договоров.
    /// </summary>
    /// <param name="performerId">ИД исполнителя договоров.</param>
    /// <param name="pageOptions">Настройки страницы.</param>
    /// <returns>Договоры ГПД исполнителя договоров.</returns>
    Task<IReadOnlyCollection<ContractGpdEntity>> GetByPerformerIdAsync(
        Guid performerId,
        PageOptionsModel? pageOptions = null);
}
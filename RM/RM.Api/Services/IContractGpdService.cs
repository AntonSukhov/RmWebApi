using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RM.Api.DTOs.Requests;
using RM.Api.DTOs.Responses;

namespace RM.Api.Services;

/// <summary>
/// Сервис договоров ГПД для работы с внешним API.
/// </summary>
public interface IContractGpdService
{
    /// <summary>
    /// Предоставляет все договоры ГПД с пагинацией.
    /// </summary>
    /// <param name="pageOptions">Настройки пагинации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Коллекция договоров ГПД.</returns>
    Task<IReadOnlyCollection<ContractGpdResponse>> GetAllAsync(
        PageOptionsRequest pageOptions,
        CancellationToken? cancellationToken = null);

    /// <summary>
    /// Предоставляет договоры ГПД указанного исполнителя договоров с пагинацией.
    /// </summary>
    /// <param name="performerId">ИД исполнителя договоров.</param>
    /// <param name="pageOptions">Настройки пагинации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Коллекция договоров ГПД исполнителя договоров.</returns>
    Task<IReadOnlyCollection<ContractGpdResponse>> GetByPerformerIdAsync(
        Guid performerId,
        PageOptionsRequest pageOptions,
        CancellationToken? cancellationToken = null);
}
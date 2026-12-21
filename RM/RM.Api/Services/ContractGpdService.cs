using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RM.Api.Constants;
using RM.Api.DTOs.Requests;
using RM.Api.GeneratedApiClients;
using RM.Api.Mapping.Extensions;
using ContractGpdResponse = RM.Api.DTOs.Responses.ContractGpdResponse;

namespace RM.Api.Services;

/// <summary>
/// Реализация сервиса договоров ГПД для работы с внешним API.
/// </summary>
public class ContractGpdService : IContractGpdService
{
    private readonly RmWebApiClient _rmWebApiClient;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ContractGpdService"/>.
    /// </summary>
    /// <param name="httpClientFactory">Фабрика для создания <see cref="HttpClient"/>.</param>
    public ContractGpdService(IHttpClientFactory httpClientFactory)
    {
        if (httpClientFactory is null)
            throw new ArgumentNullException(nameof(httpClientFactory));

        _rmWebApiClient = new RmWebApiClient(httpClientFactory.CreateClient(
            ApiClientConstants.RmWebApiClientName));
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ContractGpdResponse>> GetAllAsync(
        PageOptionsRequest pageOptions,
        CancellationToken? cancellationToken = null)
    {
        if (pageOptions is null)
            throw new ArgumentNullException(nameof(pageOptions));

        var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
        var contractGpds = await _rmWebApiClient.GetContractGpdsAsync(
            pageOptions.PageNumber,
            pageOptions.PageSize,
            cancellationTokenLocal) ?? Enumerable.Empty<GeneratedApiClients.ContractGpdResponse>();

        return contractGpds.Select(cg => cg.ToContractGpdResponse()).ToArray();
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ContractGpdResponse>> GetByPerformerIdAsync(
        Guid performerId,
        PageOptionsRequest pageOptions,
        CancellationToken? cancellationToken = null)
    {
        if (pageOptions is null)
            throw new ArgumentNullException(nameof(pageOptions));

        var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
        var contractGpds = await _rmWebApiClient.GetContractGpdsByPerformerAsync(
            performerId,
            pageOptions.PageNumber,
            pageOptions.PageSize,
            cancellationTokenLocal) ?? Enumerable.Empty<GeneratedApiClients.ContractGpdResponse>();

        return contractGpds.Select(cg => cg.ToContractGpdResponse()).ToArray();
    }
}
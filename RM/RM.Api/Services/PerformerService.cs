using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RM.Api.DTOs.Requests;
using RM.Api.GeneratedApiClients;
using RM.Api.Mapping.Extensions;
using RM.Api.Constants;
using PerformerResponse = RM.Api.DTOs.Responses.PerformerResponse;
using PerformerCreationRequest = RM.Api.DTOs.Requests.PerformerCreationRequest;
using PerformerUpdationRequest = RM.Api.DTOs.Requests.PerformerUpdationRequest;

namespace RM.Api.Services
{
    /// <summary>
    /// Реализация сервиса исполнителей договоров для работы с внешним API.
    /// </summary>
    public class PerformerService : IPerformerService
    {
        private readonly RmWebApiClient _rmWebApiClient;

        /// <summary>
        /// Инициализирует новый экземпляр <see cref="PerformerService"/>.
        /// </summary>
        /// <param name="httpClientFactory">Фабрика для создания <see cref="HttpClient"/>.</param>
        public PerformerService(IHttpClientFactory httpClientFactory)
        {
            if (httpClientFactory is null)
                throw new ArgumentNullException(nameof(httpClientFactory));

            _rmWebApiClient = new RmWebApiClient(httpClientFactory.CreateClient(
                ApiClientConstants.RmWebApiClientName));
        }
        
        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<PerformerResponse>> GetAllAsync(
            PageOptionsRequest pageOptions, 
            CancellationToken? cancellationToken = null)
        {
            var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
            var performers = await _rmWebApiClient.GetPerformersAsync(
                pageOptions.PageNumber,
                pageOptions.PageSize,
                cancellationTokenLocal) ?? Enumerable.Empty<GeneratedApiClients.PerformerResponse>();

            return performers.Select(wt => wt.ToPerformerResponse()).ToArray();
        }

       
        /// <inheritdoc/>
        public async Task<PerformerResponse?> GetByIdAsync(
            Guid performerId, 
            CancellationToken? cancellationToken = null)
        {
            var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
            var performer = await _rmWebApiClient.GetPerformerAsync(performerId, cancellationTokenLocal);

            return performer?.ToPerformerResponse();
        }

        /// <inheritdoc/>
        public async Task<Guid> CreateAsync(
            PerformerCreationRequest performerCreationRequest,
            CancellationToken? cancellationToken = null)
        {
            if (performerCreationRequest is null)
                throw new ArgumentNullException(nameof(performerCreationRequest));

            var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
            var request = performerCreationRequest.ToPerformerCreationRequest();

            return await _rmWebApiClient.CreatePerformerAsync(request, cancellationTokenLocal);
        }

        /// <inheritdoc/>
        public async Task<Guid> UpdateAsync(
            PerformerUpdationRequest performerUpdationRequest,
            CancellationToken? cancellationToken = null)
        {
            if (performerUpdationRequest is null)
                throw new ArgumentNullException(nameof(performerUpdationRequest));

            var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
            var request = performerUpdationRequest.ToPerformerUpdationRequest();

            return await _rmWebApiClient.UpdatePerformerAsync(request, cancellationTokenLocal);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid performerId, string editor, CancellationToken? cancellationToken = null)
        {
            var cancellationTokenLocal = cancellationToken ?? CancellationToken.None;
            await _rmWebApiClient.DeletePerformerAsync(performerId, editor, cancellationTokenLocal);
        }
    }
}
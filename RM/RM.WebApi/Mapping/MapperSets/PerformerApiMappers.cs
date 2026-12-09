using System;
using Infrastructure.Mapping.Interfaces;
using RM.Api.DTOs.Requests;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.MapperSets
{
    /// <summary>
    /// Реализация контейнера мапперов для работы с исполнителями договоров на уровне API.
    /// </summary>
    public class PerformerApiMappers : IPerformerApiMappers
    {
        /// <inheritdoc/>
        public IMapper<PerformerModel, PerformerResponse> ToPerformerResponse { get; }

        /// <inheritdoc/>
        public IMapper<PerformerCreationRequest, PerformerCreationModel> ToPerformerCreationModel { get; }

        /// <summary>
        /// Инициализация экземпляра <see cref="PerformerApiMappers"/>.
        /// </summary>
        /// <param name="performerResponseMapper">Маппер для преобразования <see cref="PerformerModel"/> в <see cref="PerformerResponse"/>.</param>
        /// <param name="performerCreationMapper">Маппер для преобразования <see cref="PerformerCreationRequest"/> в <see cref="PerformerCreationModel"/>.</param>
        public PerformerApiMappers(
            IMapper<PerformerModel, PerformerResponse> performerResponseMapper,
            IMapper<PerformerCreationRequest, PerformerCreationModel> performerCreationMapper)
        {
            ArgumentNullException.ThrowIfNull(performerResponseMapper, nameof(performerResponseMapper));
            ArgumentNullException.ThrowIfNull(performerCreationMapper, nameof(performerCreationMapper));

            ToPerformerResponse = performerResponseMapper;
            ToPerformerCreationModel = performerCreationMapper;
        }
    }
}
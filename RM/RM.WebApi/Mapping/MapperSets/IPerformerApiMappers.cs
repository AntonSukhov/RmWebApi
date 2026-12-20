using Infrastructure.Mapping.Interfaces;
using RM.Api.DTOs.Requests;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.MapperSets
{
    /// <summary>
    /// Контейнер мапперов для работы с исполнителями договоров на уровне API.
    /// </summary>
    public interface IPerformerApiMappers
    {
        /// <summary>
        /// Получает маппер для преобразования <see cref="PerformerModel"/> (из BLL) 
        /// в <see cref="PerformerResponse"/> (для API).
        /// </summary>
        /// <value>
        /// Маппер для преобразования <see cref="PerformerModel"/> в <see cref="PerformerResponse"/>.
        /// </value>
        public IMapper<PerformerModel, PerformerResponse> ToPerformerResponse { get; }

        /// <summary>
        /// Получает маппер для преобразования <see cref="PerformerCreationRequest"/> (из API) 
        /// в <see cref="PerformerCreationModel"/> (для BLL).
        /// </summary>
        /// <value>
        /// Маппер для преобразования <see cref="PerformerCreationRequest"/> в <see cref="PerformerCreationModel"/>.
        /// </value>
        public IMapper<PerformerCreationRequest, PerformerCreationModel> ToPerformerCreationModel { get; }

        /// <summary>
        /// Получает маппер для преобразования <see cref="PerformerUpdationRequest"/> (из API) 
        /// в <see cref="PerformerUpdationModel"/> (для BLL).
        /// </summary>
        /// <value>
        /// Маппер для преобразования <see cref="PerformerUpdationRequest"/> в <see cref="PerformerUpdationModel"/>.
        /// </value>
        public IMapper<PerformerUpdationRequest, PerformerUpdationModel> ToPerformerUpdationModel { get; }
    }
}
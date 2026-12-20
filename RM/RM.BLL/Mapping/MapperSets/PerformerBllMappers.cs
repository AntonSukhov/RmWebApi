using System;
using Infrastructure.Mapping.Interfaces;
using RM.BLL.Abstractions.Models;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Mapping.MapperSets
{
    /// <summary>
    /// Реализация контейнера мапперов для работы с исполнителями договоров на уровне BLL.
    /// </summary>
    /// <remarks>
    /// Объединяет все преобразования, необходимые сервису <see cref="PerformerService"/>.
    /// </remarks>
    public class PerformerBllMappers : IPerformerBllMappers
    {
        /// <inheritdoc/>
        public IMapper<PerformerEntity, PerformerModel> ToPerformerModel { get; }

        /// <inheritdoc/>
        public IMapper<PerformerCreationModel, PerformerEntity> ToPerformerEntity { get; }

        /// <inheritdoc/>
        public IMapper<PerformerUpdationModel, PerformerEntity> ToPerformerEntityForUpdate { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformerBllMappers"/>.
        /// </summary>
        /// <param name="entityToModelMapper">Маппер для преобразования <see cref="PerformerEntity"/> в <see cref="PerformerModel"/>.</param>
        /// <param name="creationMapper">Маппер для преобразования <see cref="PerformerCreationModel"/> в <see cref="PerformerEntity"/>.</param>
        /// <param name="updationMapper">Маппер для преобразования <see cref="PerformerUpdationModel"/> в <see cref="PerformerEntity"/>.</param>
        public PerformerBllMappers(
            IMapper<PerformerEntity, PerformerModel> entityToModelMapper,
            IMapper<PerformerCreationModel, PerformerEntity> creationMapper,
            IMapper<PerformerUpdationModel, PerformerEntity> updationMapper)
        {
            ArgumentNullException.ThrowIfNull(entityToModelMapper, nameof(entityToModelMapper));
            ArgumentNullException.ThrowIfNull(creationMapper, nameof(creationMapper));
            ArgumentNullException.ThrowIfNull(updationMapper, nameof(updationMapper));

            ToPerformerModel = entityToModelMapper;
            ToPerformerEntity = creationMapper;
            ToPerformerEntityForUpdate = updationMapper;
        }
    }
}
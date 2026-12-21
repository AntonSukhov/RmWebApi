using System;
using Infrastructure.Mapping.Interfaces;
using RM.BLL.Abstractions.Models;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Mapping.MapperSets;

/// <summary>
/// Реализация контейнера мапперов для работы с договорами ГПД на уровне BLL.
/// </summary>
/// <remarks>
/// Объединяет все преобразования, необходимые сервису <see cref="ContractGpdService"/>.
/// </remarks>
public class ContractGpdBllMappers : IContractGpdBllMappers
{
    /// <inheritdoc/>
    public IMapper<ContractGpdEntity, ContractGpdModel> ToContractGpdModel { get; }

    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdBllMappers"/>.
    /// </summary>
    /// <param name="entityToModelMapper">Маппер для преобразования <see cref="ContractGpdEntity"/> в <see cref="ContractGpdModel"/>.</param>
    public ContractGpdBllMappers(
        IMapper<ContractGpdEntity, ContractGpdModel> entityToModelMapper)
    {
        ArgumentNullException.ThrowIfNull(entityToModelMapper, nameof(entityToModelMapper));

        ToContractGpdModel = entityToModelMapper;
    }
}
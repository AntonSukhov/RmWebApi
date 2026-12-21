using System;
using Infrastructure.Mapping.Interfaces;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.MapperSets;

/// <summary>
/// Реализация контейнера мапперов для работы с договорами ГПД на уровне API.
/// </summary>
public class ContractGpdApiMappers: IContractGpdApiMappers
{
    /// <inheritdoc/>
    public IMapper<ContractGpdModel, ContractGpdResponse> ToContractGpdResponse { get; }

    /// <summary>
    /// Инициализация экземпляра <see cref="ContractGpdApiMappers"/>.
    /// </summary>
    /// <param name="responseMapper">Маппер для преобразования <see cref="ContractGpdModel"/> в <see cref="ContractGpdResponse"/>.</param>
    public ContractGpdApiMappers(
        IMapper<ContractGpdModel, ContractGpdResponse> responseMapper)
    {
        ArgumentNullException.ThrowIfNull(responseMapper, nameof(responseMapper));

        ToContractGpdResponse = responseMapper;
    }
}
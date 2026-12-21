using Infrastructure.Mapping.Interfaces;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Models;
using RM.WebApi.Controllers;

namespace RM.WebApi.Mapping.MapperSets;

/// <summary>
/// Контейнер мапперов для работы с договорами ГПД на уровне API.
/// </summary>
/// <remarks>
/// Объединяет все преобразования, необходимые контроллеру <see cref="ContractGpdController"/>.
/// </remarks>
public interface IContractGpdApiMappers
{
    /// <summary>
    /// Получает маппер для преобразования <see cref="ContractGpdModel"/> (из BLL) 
    /// в <see cref="ContractGpdResponse"/> (для API).
    /// </summary>
    /// <value>
    /// Маппер для преобразования <see cref="ContractGpdModel"/> в <see cref="ContractGpdResponse"/>.
    /// </value>
    public IMapper<ContractGpdModel, ContractGpdResponse> ToContractGpdResponse { get; }
}
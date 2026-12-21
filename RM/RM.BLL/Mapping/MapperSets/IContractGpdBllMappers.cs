using Infrastructure.Mapping.Interfaces;
using RM.BLL.Abstractions.Models;
using RM.BLL.Services;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Mapping.MapperSets;

/// <summary>
/// Контейнер мапперов для работы с договорами ГПД на уровне BLL.
/// </summary>
/// <remarks>
/// Объединяет все преобразования, необходимые сервису <see cref="ContractGpdService"/>.
/// </remarks>
public interface IContractGpdBllMappers
{
    /// <summary>
    /// Получает маппер для преобразования <see cref="ContractGpdEntity"/> 
    /// в <see cref="ContractGpdModel"/>.
    /// </summary>
    /// <value>
    /// Маппер для преобразования <see cref="ContractGpdEntity"/> в <see cref="ContractGpdModel"/>.
    /// </value>
    public IMapper<ContractGpdEntity, ContractGpdModel> ToContractGpdModel { get; }
}
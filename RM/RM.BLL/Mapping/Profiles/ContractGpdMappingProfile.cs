using AutoMapper;
using RM.BLL.Abstractions.Models;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Mapping.Profiles;

/// <summary>
/// Профиль AutoMapper для настроек преобразований между:
/// <list type="bullet">
///   <item><see cref="ContractGpdEntity"/> (из DAL)</item>
///   <item><see cref="ContractGpdModel"/> (из BLL)</item>
/// </list>
/// </summary>
public class ContractGpdMappingProfile: Profile
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdMappingProfile"/>.
    /// </summary>
    public ContractGpdMappingProfile()
    {
        CreateMap<ContractGpdEntity, ContractGpdModel>();
    }
}
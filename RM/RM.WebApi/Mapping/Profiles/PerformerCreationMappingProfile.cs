using AutoMapper;
using RM.Api.DTOs.Requests;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.Profiles;

/// <summary>
/// Профиль AutoMapper для настроек преобразований между:
/// <list type="bullet">
///   <item><see cref="PerformerCreationRequest"/> (из Api)</item>
///   <item><see cref="PerformerCreationModel"/> (из BLL)</item>
/// </list>
/// </summary>
public class PerformerCreationMappingProfile: Profile
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="PerformerCreationMappingProfile"/>.
    /// </summary>
    public PerformerCreationMappingProfile()
    {
        CreateMap<PerformerCreationRequest, PerformerCreationModel>();
    }
}

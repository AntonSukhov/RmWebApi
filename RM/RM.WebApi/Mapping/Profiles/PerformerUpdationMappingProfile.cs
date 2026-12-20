using System;
using AutoMapper;
using RM.Api.DTOs.Requests;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.Profiles;

/// <summary>
/// Профиль AutoMapper для настроек преобразований между:
/// <list type="bullet">
///   <item><see cref="PerformerUpdationRequest"/> (из Api)</item>
///   <item><see cref="PerformerUpdationModel"/> (из BLL)</item>
/// </list>
/// </summary>
public class PerformerUpdationMappingProfile: Profile
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="PerformerUpdationMappingProfile"/>.
    /// </summary>
    public PerformerUpdationMappingProfile()
    {
        CreateMap<PerformerUpdationRequest, PerformerUpdationModel>()
            .ForMember(dst => dst.PassportIssueDate,
                       expr => expr.MapFrom(src => DateOnly.FromDateTime(src.PassportIssueDate)))
            .ForMember(dst => dst.PassportBirthDate,
                       expr => expr.MapFrom(src => DateOnly.FromDateTime(src.PassportBirthDate)));
    }
}
using System;
using AutoMapper;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.Profiles;

/// <summary>
/// Профиль AutoMapper для настроек преобразований между:
/// <list type="bullet">
///   <item><see cref="PerformerModel"/> (из BLL)</item>
///   <item><see cref="PerformerResponse"/> (из Api)</item>
/// </list>
/// </summary>
public class PerformerMappingProfile: Profile
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="PerformerMappingProfile"/>.
    /// </summary>
        public PerformerMappingProfile()
        {
            CreateMap<PerformerModel, PerformerResponse>()
                .ForMember(dst => dst.CreateDate,
                           expr => expr.MapFrom(src => src.CreateDate.UtcDateTime))
                .ForMember(dst => dst.EditDate,
                           expr => expr.MapFrom(src => src.EditDate.HasValue
                               ? src.EditDate.Value.UtcDateTime
                               : (DateTime?)null))
                .ForMember(dst => dst.PassportIssueDate,
                           expr => expr.MapFrom(src => src.PassportIssueDate.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dst => dst.PassportBirthDate,
                           expr => expr.MapFrom(src => src.PassportBirthDate.ToDateTime(TimeOnly.MinValue)));
        }
}

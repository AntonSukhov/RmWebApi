using System;
using AutoMapper;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Models;

namespace RM.WebApi.Mapping.Profiles;

/// <summary>
/// Профиль AutoMapper для настроек преобразований между:
/// <list type="bullet">
///   <item><see cref="ContractGpdModel"/> (из BLL)</item>
///   <item><see cref="ContractGpdResponse"/> (из Api)</item>
/// </list>
/// </summary>
public class ContractGpdMappingProfile: Profile
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdMappingProfile"/>.
    /// </summary>
    public ContractGpdMappingProfile()
    {
        CreateMap<ContractGpdModel, ContractGpdResponse>()
            .ForMember(dst => dst.SigningDate,
                       expr => expr.MapFrom(src => src.SigningDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dst => dst.HoldingDate,
                       expr => expr.MapFrom(src => src.HoldingDate.HasValue
                           ? src.HoldingDate.Value.ToDateTime(TimeOnly.MinValue)
                           : (DateTime?)null))
            .ForMember(dst => dst.ProxyDate,
                       expr => expr.MapFrom(src => src.ProxyDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dst => dst.StartDate,
                       expr => expr.MapFrom(src => src.StartDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dst => dst.EndDate,
                       expr => expr.MapFrom(src => src.EndDate.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dst => dst.PaymentDate,
                       expr => expr.MapFrom(src => src.PaymentDate.HasValue
                           ? src.PaymentDate.Value.ToDateTime(TimeOnly.MinValue)
                           : (DateTime?)null));
    }
}
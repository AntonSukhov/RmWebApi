using AutoMapper;
using RM.BLL.Abstractions.Models;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Mapping.Profiles
{
    /// <summary>
    /// Профиль AutoMapper для настроек преобразований между:
    /// <list type="bullet">
    ///   <item><see cref="PerformerUpdationModel"/> (из BLL)</item>
    ///   <item><see cref="PerformerEntity"/> (из DAL)</item>
    /// </list>
    /// </summary>
    public class PerformerUpdationMappingProfile: Profile
    {
        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformerUpdationMappingProfile"/>.
        /// </summary>
        public PerformerUpdationMappingProfile()
        {
            CreateMap<PerformerUpdationModel, PerformerEntity>()
                .ForMember(dal => dal.EntityId, expr => expr.Ignore())
                .ForMember(dal => dal.CreateDate, expr => expr.Ignore())
                .ForMember(dal => dal.Creator, expr => expr.Ignore())
                .ForMember(dal => dal.EditDate, expr => expr.Ignore());
        }
    }
}
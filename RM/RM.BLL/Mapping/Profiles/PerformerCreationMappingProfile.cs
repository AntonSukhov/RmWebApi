using AutoMapper;
using RM.BLL.Abstractions.Models;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Mapping.Profiles
{
    /// <summary>
    /// Профиль AutoMapper для настроек преобразований между:
    /// <list type="bullet">
    ///   <item><see cref="PerformerCreationModel"/> (из BLL)</item>
    ///   <item><see cref="PerformerEntity"/> (из DAL)</item>
    /// </list>
    /// </summary>
    public class PerformerCreationMappingProfile: Profile
    {
        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformerCreationMappingProfile"/>.
        /// </summary>
        public PerformerCreationMappingProfile()
        {
            CreateMap<PerformerCreationModel, PerformerEntity>()
                .ForMember(dal => dal.Id, expr => expr.Ignore())
                .ForMember(dal => dal.EntityId, expr => expr.Ignore())
                .ForMember(dal => dal.CreateDate, expr => expr.Ignore())
                .ForMember(dal => dal.EditDate, expr => expr.Ignore())
                .ForMember(dal => dal.Editor, expr => expr.Ignore());
        }
    }
}

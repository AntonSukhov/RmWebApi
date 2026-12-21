using AutoMapper;
using Infrastructure.Mapping.AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Mapping.MapperSets;
using RM.BLL.Mapping.Profiles;
using RM.BLL.Validators;
using RM.DAL.Abstractions.Entities;
using RM.DAL.Abstractions.Repositories;

namespace RM.BLL.Tests.Services.ContractGpdService;

/// <summary>
/// Фикстура для тестирования методов сервиса <see cref="IContractGpdService"/>.
/// </summary>
public class ContractGpdServiceFixture
{
    /// <summary>
    /// Получает мок-объект репозитория договоров ГПД.
    /// </summary>
    /// <value>
    /// Мок-объект репозитория договоров ГПД.
    /// </value>
    public Mock<IContractGpdRepository> ContractGpdRepositoryMock { get; }

    /// <summary>
    /// Получает сервис договоров ГПД.
    /// </summary>
    /// <value>
    /// Сервис договоров ГПД.
    /// </value>
    public IContractGpdService ContractGpdService { get; }

    /// <summary>
    /// Получает компаратор для сравнения объектов <see cref="ContractGpdModel"/>.
    /// </summary>
    /// <value>
    /// Компаратор для сравнения объектов <see cref="ContractGpdModel"/>.
    /// </value>
    public IEqualityComparer<ContractGpdModel?> ContractGpdModelEqualityComparer { get; }

    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdServiceFixture"/>.
    /// </summary>
    public ContractGpdServiceFixture()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PageOptionsMappingProfile>();
            cfg.AddProfile<ContractGpdMappingProfile>();
        },
        NullLoggerFactory.Instance);

        config.AssertConfigurationIsValid();

        var mapper = config.CreateMapper();
        var pageOptionsMapper = new Mapper<PageOptionsModel, Infrastructure.Shared.Models.PageOptionsModel>(mapper);
        var contractGpdMapper = new Mapper<ContractGpdEntity, ContractGpdModel>(mapper);

        var pageOptionsBllMappers = new PageOptionsBllMappers(pageOptionsMapper);
        var contractGpdBllMappers = new ContractGpdBllMappers(contractGpdMapper);

        ContractGpdRepositoryMock = new Mock<IContractGpdRepository>();
        ContractGpdModelEqualityComparer = new ContractGpdModelEqualityComparer();

        var pageOptionsValidator = new PageOptionsValidator();

        ContractGpdService = new BLL.Services.ContractGpdService(ContractGpdRepositoryMock.Object,
            pageOptionsValidator,
            pageOptionsBllMappers,
            contractGpdBllMappers);
    }
}
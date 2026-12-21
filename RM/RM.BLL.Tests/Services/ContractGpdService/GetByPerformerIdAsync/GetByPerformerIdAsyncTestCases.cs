using Infrastructure.Testing.Common;
using Infrastructure.Testing.TestCases;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Tests.TestSupport.Constants;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Tests.Services.ContractGpdService.GetByPerformerIdAsync;

/// <summary>
/// Набор тестовых сценариев для проверки метода <see cref="IContractGpdService.GetByPerformerIdAsync"/>.
/// </summary>
public static class GetByPerformerIdAsyncTestCases
{
    private static readonly Guid _performerId = Guid.NewGuid();
    private static readonly Guid _contractGpdId1 = Guid.NewGuid();
    private static readonly Guid _contractGpdId2 = Guid.NewGuid();
    private static readonly Guid _contractGpdId3 = Guid.NewGuid();

    /// <summary>
    /// Получает сценарии успешного выполнения метода <see cref="IContractGpdService.GetByPerformerIdAsync"/>.
    /// </summary>
    public static TheoryData<TestCaseWithStubs<(Guid PerformerId, PageOptionsModel? PageOptions), IReadOnlyCollection<ContractGpdModel>>>
        SuccessTestCases
        {
            get
            {
                var theoryData = new TheoryData<
                    TestCaseWithStubs<(Guid PerformerId, PageOptionsModel? PageOptions), IReadOnlyCollection<ContractGpdModel>>>
                {
                    new() {
                        ScenarioNumber = 1,
                        Description = "Проверка успешного постраничного получения договоров ГПД исполнителя договоров.",
                        InputData = (PerformerId: _performerId, PageOptions: new PageOptionsModel { PageNumber = 1, PageSize = 100 }),
                        OutputData =
                        [
                            CreateContractGpdModel(_contractGpdId1, "Contract1"),
                            CreateContractGpdModel(_contractGpdId2, "Contract2"),
                            CreateContractGpdModel(_contractGpdId3, "Contract3")
                        ],
                        StubOutputs = new Dictionary<StubOutputKey, StubOutput>
                        {
                            [new StubOutputKey(RepositoryMethodNames.ContractGpdRepository.GetByPerformerIdAsync,
                                StubSequenceConstants.First)] = new StubOutput
                            {
                                OutputData = new []
                                {
                                    CreateContractGpdEntity(_contractGpdId1, "Contract1"),
                                    CreateContractGpdEntity(_contractGpdId2, "Contract2"),
                                    CreateContractGpdEntity(_contractGpdId3, "Contract3")
                                },
                                ExpectedType = typeof(IReadOnlyCollection<ContractGpdEntity>)
                            }
                        }
                    },
                    new() {
                        ScenarioNumber = 2,
                        Description = "Проверка успешного получения всех договоров ГПД исполнителя договоров (без постраничного разбиения).",
                        InputData = (PerformerId: _performerId, PageOptions: (PageOptionsModel?)null),
                        OutputData =
                        [
                            CreateContractGpdModel(_contractGpdId1, "Contract1"),
                            CreateContractGpdModel(_contractGpdId2, "Contract2")
                        ],
                        StubOutputs = new Dictionary<StubOutputKey, StubOutput>
                        {
                            [new StubOutputKey(RepositoryMethodNames.ContractGpdRepository.GetByPerformerIdAsync,
                                StubSequenceConstants.First)] = new StubOutput
                            {
                                OutputData = new []
                                {
                                    CreateContractGpdEntity(_contractGpdId1, "Contract1"),
                                    CreateContractGpdEntity(_contractGpdId2, "Contract2")
                                },
                                ExpectedType = typeof(IReadOnlyCollection<ContractGpdEntity>)
                            }
                        }
                    },
                    new() {
                        ScenarioNumber = 3,
                        Description = "Проверка успешного постраничного получения договоров ГПД исполнителя договоров. PageSize равен 1000 (граничное значение).",
                        InputData = (PerformerId: _performerId, PageOptions: new PageOptionsModel { PageNumber = 1, PageSize = 1000 }),
                        OutputData =
                        [
                            CreateContractGpdModel(_contractGpdId1, "Contract1")
                        ],
                        StubOutputs = new Dictionary<StubOutputKey, StubOutput>
                        {
                            [new StubOutputKey(RepositoryMethodNames.ContractGpdRepository.GetByPerformerIdAsync,
                                StubSequenceConstants.First)] = new StubOutput
                            {
                                OutputData = new []
                                {
                                    CreateContractGpdEntity(_contractGpdId1, "Contract1")
                                },
                                ExpectedType = typeof(IReadOnlyCollection<ContractGpdEntity>)
                            }
                        }
                    },
                    new() {
                        ScenarioNumber = 4,
                        Description = "Проверка успешного получения договоров ГПД исполнителя договоров без договоров (пустой результат).",
                        InputData = (PerformerId: _performerId, PageOptions: new PageOptionsModel { PageNumber = 1, PageSize = 100 }),
                        OutputData = [],
                        StubOutputs = new Dictionary<StubOutputKey, StubOutput>
                        {
                            [new StubOutputKey(RepositoryMethodNames.ContractGpdRepository.GetByPerformerIdAsync,
                                StubSequenceConstants.First)] = new StubOutput
                            {
                                OutputData = Array.Empty<ContractGpdEntity>(),
                                ExpectedType = typeof(IReadOnlyCollection<ContractGpdEntity>)
                            }
                        }
                    },
                };

                return theoryData;
            }
        }

    /// <summary>
    /// Получает сценарии неуспешного выполнения метода <see cref="IContractGpdService.GetByPerformerIdAsync"/>.
    /// </summary>
    public static TheoryData<TestCaseInput<PageOptionsModel>> UnSuccessTestCases
    {
        get
        {
            var theoryData = new TheoryData<TestCaseInput<PageOptionsModel>>
            {
                new() {
                    ScenarioNumber = 1,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageNumber равен 0.",
                    InputData = new PageOptionsModel { PageNumber = 0, PageSize = 100},
                },
                new() {
                    ScenarioNumber = 2,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageNumber меньше 0.",
                    InputData = new PageOptionsModel { PageNumber = -1, PageSize = 100},
                },
                new() {
                    ScenarioNumber = 3,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageSize равен 0.",
                    InputData = new PageOptionsModel { PageNumber = 1, PageSize = 0},
                },
                new() {
                    ScenarioNumber = 4,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageSize меньше 0.",
                    InputData = new PageOptionsModel { PageNumber = 1, PageSize = -1},
                },
                new() {
                    ScenarioNumber = 5,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageNumber и PageSize равны 0.",
                    InputData = new PageOptionsModel { PageNumber = 0, PageSize = 0},
                },
                new() {
                    ScenarioNumber = 6,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageNumber и PageSize равны -1.",
                    InputData = new PageOptionsModel { PageNumber = -1, PageSize = -1},
                },
                new() {
                    ScenarioNumber = 7,
                    Description = "Проверка неуспешного постраничного получения договоров ГПД. PageSize больше 1000.",
                    InputData = new PageOptionsModel { PageNumber = 1, PageSize = 1001},
                }
            };

            return theoryData;
        }
    }

    private static ContractGpdEntity CreateContractGpdEntity(Guid id, string number) => new()
    {
        Id = id,
        Number = number,
        SigningDate = new DateOnly(2021, 1, 15),
        HoldingDate = new DateOnly(2021, 1, 20),
        ProxyDate = new DateOnly(2021, 1, 10),
        PaymentSum = 1500.50m,
        PerformerId = _performerId,
        ShopId = 42,
        ShopName = "Магазин1",
        Confidant = "Доверенное лицо",
        CompanyId = 7,
        CompanyName = "ООО \"Компания1\"",
        CompanyAddress = "г. Москва, ул. Ленина, д. 1",
        CompanyInnAndKpp = "7701234567",
        CompanyAccountNumber = "40702810100000000001",
        CompanyAccountBank = "Банк1",
        CompanyCorrespondentAccountNumber = "30101810",
        CompanyBik = "044525225",
        CompanyOgrn = "10277001",
        ContractGpdId = null,
        ShopAddress = "г. Москва, пр. Мира, д. 2",
        StartDate = new DateOnly(2021, 2, 1),
        EndDate = new DateOnly(2021, 12, 31),
        PaymentDate = new DateOnly(2021, 2, 10),
        Place = "г. Москва",
        OriginalReceived = true
    };

    private static ContractGpdModel CreateContractGpdModel(Guid id, string number) => new()
    {
        Id = id,
        Number = number,
        SigningDate = new DateOnly(2021, 1, 15),
        HoldingDate = new DateOnly(2021, 1, 20),
        ProxyDate = new DateOnly(2021, 1, 10),
        PaymentSum = 1500.50m,
        PerformerId = _performerId,
        ShopId = 42,
        ShopName = "Магазин1",
        Confidant = "Доверенное лицо",
        CompanyId = 7,
        CompanyName = "ООО \"Компания1\"",
        CompanyAddress = "г. Москва, ул. Ленина, д. 1",
        CompanyInnAndKpp = "7701234567",
        CompanyAccountNumber = "40702810100000000001",
        CompanyAccountBank = "Банк1",
        CompanyCorrespondentAccountNumber = "30101810",
        CompanyBik = "044525225",
        CompanyOgrn = "10277001",
        ContractGpdId = null,
        ShopAddress = "г. Москва, пр. Мира, д. 2",
        StartDate = new DateOnly(2021, 2, 1),
        EndDate = new DateOnly(2021, 12, 31),
        PaymentDate = new DateOnly(2021, 2, 10),
        Place = "г. Москва",
        OriginalReceived = true
    };
}
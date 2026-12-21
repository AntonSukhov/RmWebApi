using Infrastructure.Testing.Common;
using Infrastructure.Testing.TestCases;
using Infrastructure.Testing.XUnit;
using Moq;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Exceptions;
using RM.BLL.Tests.Services.ContractGpdService;
using RM.BLL.Tests.TestSupport.Constants;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Tests.Services.ContractGpdService.GetByPerformerIdAsync;

/// <summary>
/// Тесты для метода <see cref="IContractGpdService.GetByPerformerIdAsync"/>.
/// </summary>
public class GetByPerformerIdAsyncTests : BaseTest<ContractGpdServiceFixture>
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="GetByPerformerIdAsyncTests"/>.
    /// </summary>
    /// <param name="fixture">Настройка контекста для тестирования сервиса договоров ГПД.</param>
    public GetByPerformerIdAsyncTests(ContractGpdServiceFixture fixture) : base(fixture){}

    /// <summary>
    /// Проверяет, что метод <see cref="IContractGpdService.GetByPerformerIdAsync"/> успешно получает
    /// договоры ГПД указанного исполнителя договоров.
    /// </summary>
    [Theory]
    [MemberData(nameof(GetByPerformerIdAsyncTestCases.SuccessTestCases),
                MemberType = typeof(GetByPerformerIdAsyncTestCases))]
    public async Task SucceedsForValidRequest(TestCaseWithStubs<(Guid PerformerId, PageOptionsModel? PageOptions), IReadOnlyCollection<ContractGpdModel>>
        testCase)
    {
        // Arrange:
        var (performerId, pageOptions) = testCase.InputData;

        var stubOutput = testCase.StubOutputs[new StubOutputKey(
            RepositoryMethodNames.ContractGpdRepository.GetByPerformerIdAsync,
            StubSequenceConstants.First)];
        var stubOutputData = stubOutput.GetOutputData<IReadOnlyCollection<ContractGpdEntity>>()?? [];

        _fixture.ContractGpdRepositoryMock.Setup(p => p.GetByPerformerIdAsync(
                                                        performerId,
                                                        It.IsAny<Infrastructure.Shared.Models.PageOptionsModel>()))
                                           .ReturnsAsync(stubOutputData);

        // Act:
        var results = await _fixture.ContractGpdService.GetByPerformerIdAsync(performerId, pageOptions);

        // Assert:
        Assert.Equal(results, testCase.OutputData, _fixture.ContractGpdModelEqualityComparer);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IContractGpdService.GetByPerformerIdAsync"/> неуспешно получает
    /// договоры ГПД при некорректных настройках страницы: репозиторий не вызывается.
    /// </summary>
    [Theory]
    [MemberData(nameof(GetByPerformerIdAsyncTestCases.UnSuccessTestCases),
                MemberType = typeof(GetByPerformerIdAsyncTestCases))]
    public async Task FailsForInvalidRequest(TestCaseInput<PageOptionsModel> testCase)
    {
        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.ContractGpdRepositoryMock.Reset();

        // Arrange & Act & Assert:
        var exception = await Assert.ThrowsAnyAsync<Exception>(
            async () => await _fixture.ContractGpdService.GetByPerformerIdAsync(Guid.NewGuid(), testCase.InputData)
        );

        // Проверяем, что исключение относится к разрешённым типам
        Assert.True(
            exception is ValidationException ||
            exception is ValidationAggregationException
        );

        _fixture.ContractGpdRepositoryMock.Verify(
            p => p.GetByPerformerIdAsync(It.IsAny<Guid>(), It.IsAny<Infrastructure.Shared.Models.PageOptionsModel>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IContractGpdService.GetByPerformerIdAsync"/> передаёт в репозиторий
    /// ИД исполнителя договоров без изменений и преобразованные настройки страницы.
    /// </summary>
    [Fact]
    public async Task PassesPerformerIdAndMappedPageOptionsToRepository()
    {
        // Arrange:
        var performerId = Guid.NewGuid();
        var pageOptions = new PageOptionsModel { PageNumber = 2, PageSize = 50 };

        _fixture.ContractGpdRepositoryMock.Setup(p => p.GetByPerformerIdAsync(
                                                        It.IsAny<Guid>(),
                                                        It.IsAny<Infrastructure.Shared.Models.PageOptionsModel>()))
                                           .ReturnsAsync(Array.Empty<ContractGpdEntity>());

        // Act:
        await _fixture.ContractGpdService.GetByPerformerIdAsync(performerId, pageOptions);

        // Assert:
        _fixture.ContractGpdRepositoryMock.Verify(
            p => p.GetByPerformerIdAsync(
                performerId,
                It.Is<Infrastructure.Shared.Models.PageOptionsModel>(o =>
                    o.PageNumber == pageOptions.PageNumber && o.PageSize == pageOptions.PageSize)),
            Times.Once);
    }
}
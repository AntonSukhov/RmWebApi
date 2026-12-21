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

namespace RM.BLL.Tests.Services.ContractGpdService.GetAllAsync;

/// <summary>
/// Тесты для метода <see cref="IContractGpdService.GetAllAsync"/>.
/// </summary>
public class GetAllAsyncTests : BaseTest<ContractGpdServiceFixture>
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="GetAllAsyncTests"/>.
    /// </summary>
    /// <param name="fixture">Настройка контекста для тестирования сервиса договоров ГПД.</param>
    public GetAllAsyncTests(ContractGpdServiceFixture fixture) : base(fixture) { }

    /// <summary>
    /// Проверяет, что метод <see cref="IContractGpdService.GetAllAsync"/> успешно получает
    /// все договоры ГПД.
    /// </summary>
    [Theory]
    [MemberData(nameof(GetAllAsyncTestCases.SuccessTestCases),
                MemberType = typeof(GetAllAsyncTestCases))]
    public async Task SucceedsForValidRequest(TestCaseWithStubs<PageOptionsModel?, IReadOnlyCollection<ContractGpdModel>>
        testCase)
    {
        // Arrange:
        var stubOutput = testCase.StubOutputs[new StubOutputKey(
            RepositoryMethodNames.ContractGpdRepository.GetAllAsync,
            StubSequenceConstants.First)];
        var stubOutputData = stubOutput.GetOutputData<IReadOnlyCollection<ContractGpdEntity>>() ?? [];

        _fixture.ContractGpdRepositoryMock.Setup(p => p.GetAllAsync(
                                                        It.IsAny<Infrastructure.Shared.Models.PageOptionsModel>()))
                                           .ReturnsAsync(stubOutputData);

        // Act:
        var results = await _fixture.ContractGpdService.GetAllAsync(testCase.InputData);

        // Assert:
        Assert.Equal(results, testCase.OutputData, _fixture.ContractGpdModelEqualityComparer);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IContractGpdService.GetAllAsync"/> неуспешно получает
    /// договоры ГПД при некорректных настройках страницы: репозиторий не вызывается.
    /// </summary>
    [Theory]
    [MemberData(nameof(GetAllAsyncTestCases.UnSuccessTestCases),
                MemberType = typeof(GetAllAsyncTestCases))]
    public async Task FailsForInvalidRequest(TestCaseInput<PageOptionsModel> testCase)
    {
        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.ContractGpdRepositoryMock.Reset();

        // Arrange & Act & Assert:
        var exception = await Assert.ThrowsAnyAsync<Exception>(
            async () => await _fixture.ContractGpdService.GetAllAsync(testCase.InputData)
        );

        // Проверяем, что исключение относится к разрешённым типам
        Assert.True(
            exception is ValidationException ||
            exception is ValidationAggregationException
        );

        _fixture.ContractGpdRepositoryMock.Verify(
            p => p.GetAllAsync(It.IsAny<Infrastructure.Shared.Models.PageOptionsModel>()),
            Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IContractGpdService.GetAllAsync"/> передаёт в репозиторий
    /// преобразованные настройки страницы.
    /// </summary>
    [Fact]
    public async Task PassesMappedPageOptionsToRepository()
    {
        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.ContractGpdRepositoryMock.Reset();

        var pageOptions = new PageOptionsModel { PageNumber = 2, PageSize = 50 };

        _fixture.ContractGpdRepositoryMock.Setup(p => p.GetAllAsync(
                                                        It.IsAny<Infrastructure.Shared.Models.PageOptionsModel>()))
                                           .ReturnsAsync(Array.Empty<ContractGpdEntity>());

        // Act:
        await _fixture.ContractGpdService.GetAllAsync(pageOptions);

        // Assert:
        _fixture.ContractGpdRepositoryMock.Verify(
            p => p.GetAllAsync(
                It.Is<Infrastructure.Shared.Models.PageOptionsModel>(o =>
                    o.PageNumber == pageOptions.PageNumber && o.PageSize == pageOptions.PageSize)),
            Times.Once);
    }
}

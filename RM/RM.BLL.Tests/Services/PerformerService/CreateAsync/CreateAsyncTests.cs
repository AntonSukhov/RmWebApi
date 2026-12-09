using Infrastructure.Testing.Common;
using Infrastructure.Testing.TestCases;
using Infrastructure.Testing.XUnit;
using Moq;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Exceptions;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Tests.Services.PerformerService.CreateAsync;

/// <summary>
/// Тесты для метода <see cref="IPerformerService.CreateAsync"/>.
/// </summary>
public class CreateAsyncTests : BaseTest<PerformerServiceFixture>
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="CreateAsyncTests"/>.
    /// </summary>
    /// <param name="fixture">Настройка контекста для тестирования сервиса исполнителей договоров.</param>
    public CreateAsyncTests(PerformerServiceFixture fixture) : base(fixture) { }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.CreateAsync"/> успешно создаёт исполнителя
    /// договоров и возвращает его ИД.
    /// </summary>
    [Theory]
    [MemberData(nameof(CreateAsyncTestCases.SuccessTestCases),
                MemberType = typeof(CreateAsyncTestCases))]
    public async Task SucceedsForValidInput(TestCaseInputWithStubs<PerformerCreationModel> testCase)
    {
        // Arrange:
        PerformerEntity? createdPerformer = null;

        _fixture.PerformerRepositoryMock.Setup(p => p.CreateAsync(It.IsAny<PerformerEntity>()))
                                       .Callback<PerformerEntity>(p => createdPerformer = p)
                                       .Returns(Task.CompletedTask);

        // Act:
        var result = await _fixture.PerformerService.CreateAsync(testCase.InputData);

        // Assert:
        Assert.NotEqual(Guid.Empty, result);
        Assert.NotNull(createdPerformer);
        Assert.Equal(result, createdPerformer!.Id);
        Assert.Equal(createdPerformer.Id, createdPerformer.EntityId);
        Assert.NotEqual(default, createdPerformer.CreateDate);
        Assert.Null(createdPerformer.EditDate);
        Assert.Null(createdPerformer.Editor);
        Assert.Equal(testCase.InputData.Creator, createdPerformer.Creator);
        Assert.Equal(testCase.InputData.Snils, createdPerformer.Snils);
        Assert.Equal(testCase.InputData.Inn, createdPerformer.Inn);
        Assert.Equal(testCase.InputData.Surname, createdPerformer.Surname);
        Assert.Equal(testCase.InputData.Name, createdPerformer.Name);
        Assert.Equal(testCase.InputData.Patronymic, createdPerformer.Patronymic);
        Assert.Equal((int)testCase.InputData.Gender, createdPerformer.Gender);
        Assert.Equal(testCase.InputData.PassportNumber, createdPerformer.PassportNumber);
        Assert.Equal(testCase.InputData.PassportSeries, createdPerformer.PassportSeries);
        Assert.Equal(testCase.InputData.PassportIssuePlace, createdPerformer.PassportIssuePlace);
        Assert.Equal(testCase.InputData.PassportIssueDate, createdPerformer.PassportIssueDate);
        Assert.Equal(testCase.InputData.PassportDepartmentCode, createdPerformer.PassportDepartmentCode);
        Assert.Equal(testCase.InputData.PassportBirthPlace, createdPerformer.PassportBirthPlace);
        Assert.Equal(testCase.InputData.PassportBirthDate, createdPerformer.PassportBirthDate);
        Assert.Equal(testCase.InputData.PassportRegistrationPlace, createdPerformer.PassportRegistrationPlace);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.CreateAsync"/> не создаёт исполнителя
    /// договоров при некорректных входных данных: ошибка относится к ожидаемому полю,
    /// а репозиторий не вызывается.
    /// </summary>
    [Theory]
    [MemberData(nameof(CreateAsyncTestCases.UnSuccessTestCases),
                MemberType = typeof(CreateAsyncTestCases))]
    public async Task FailsForInvalidInput(PerformerCreationInvalidCase testCase)
    {
        // Act:
        var exception = await Assert.ThrowsAnyAsync<Exception>(
            async () => await _fixture.PerformerService.CreateAsync(testCase.InputData));

        // Assert: исключение валидации содержит ошибку именно по ожидаемому полю.
        var failedFieldNames = exception switch
        {
            ValidationException ve => [ve.FieldName],
            ValidationAggregationException vae => vae.InnerValidationExceptions
                                                      .Select(e => e.FieldName)
                                                      .ToArray(),
            _ => []
        };

        Assert.True(failedFieldNames.Length > 0,
            $"Ожидалось исключение валидации, получено: {exception.GetType().Name}.");
        Assert.Contains(testCase.ExpectedFieldName, failedFieldNames);

        _fixture.PerformerRepositoryMock.Verify(
            p => p.CreateAsync(It.IsAny<PerformerEntity>()), Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.CreateAsync"/> выбрасывает
    /// <see cref="ArgumentNullException"/> при передаче <see langword="null"/>.
    /// </summary>
    [Fact]
    public async Task ThrowsForNullModel()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _fixture.PerformerService.CreateAsync(null!));
    }
}

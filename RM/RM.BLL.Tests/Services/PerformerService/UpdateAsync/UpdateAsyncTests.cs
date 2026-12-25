using Infrastructure.Testing.Common;
using Infrastructure.Testing.TestCases;
using Infrastructure.Testing.XUnit;
using Moq;
using RM.BLL.Abstractions.Enums;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Exceptions;
using RM.BLL.Tests.TestSupport.Constants;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Tests.Services.PerformerService.UpdateAsync;

/// <summary>
/// Тесты для метода <see cref="IPerformerService.UpdateAsync"/>.
/// </summary>
public class UpdateAsyncTests : BaseTest<PerformerServiceFixture>
{
    /// <summary>
    /// Инициализирует экземпляр <see cref="UpdateAsyncTests"/>.
    /// </summary>
    /// <param name="fixture">Настройка контекста для тестирования сервиса исполнителей договоров.</param>
    public UpdateAsyncTests(PerformerServiceFixture fixture) : base(fixture) { }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.UpdateAsync"/> успешно обновляет исполнителя
    /// договоров: передаёт в репозиторий сущность с новыми данными и заполненной датой редактирования,
    /// а в качестве результата возвращает ИД новой версии исполнителя договоров.
    /// </summary>
    [Theory]
    [MemberData(nameof(UpdateAsyncTestCases.SuccessTestCases),
                MemberType = typeof(UpdateAsyncTestCases))]
    public async Task SucceedsForValidInput(TestCaseInputWithStubs<PerformerUpdationModel> testCase)
    {
        // Arrange:
        var getByIdAsyncStubOutput = testCase.StubOutputs[new StubOutputKey(
            RepositoryMethodNames.PerformerRepository.GetByIdAsync,
            StubSequenceConstants.First)];
        var getByIdAsyncStubOutputData = getByIdAsyncStubOutput.GetOutputData<PerformerEntity>();

        PerformerEntity? updatedPerformer = null;

        // ИД новой версии, который репозиторий возвращает после сохранения.
        var newVersionId = Guid.NewGuid();

        _fixture.PerformerRepositoryMock.Setup(p => p.GetByIdAsync(It.IsAny<Guid>()))
                                       .ReturnsAsync(getByIdAsyncStubOutputData);

        _fixture.PerformerRepositoryMock.Setup(p => p.UpdateAsync(It.IsAny<PerformerEntity>()))
                                       .Callback<PerformerEntity>(p => updatedPerformer = p)
                                       .ReturnsAsync(newVersionId);

        // Act:
        var result = await _fixture.PerformerService.UpdateAsync(testCase.InputData);

        // Assert:
        Assert.NotNull(updatedPerformer);
        Assert.Equal(testCase.InputData.Id, updatedPerformer!.Id);
        Assert.NotEqual(default, updatedPerformer.EditDate);
        Assert.Equal(testCase.InputData.Editor, updatedPerformer.Editor);
        Assert.Equal(testCase.InputData.Snils, updatedPerformer.Snils);
        Assert.Equal(testCase.InputData.Inn, updatedPerformer.Inn);
        Assert.Equal(testCase.InputData.Surname, updatedPerformer.Surname);
        Assert.Equal(testCase.InputData.Name, updatedPerformer.Name);
        Assert.Equal(testCase.InputData.Patronymic, updatedPerformer.Patronymic);
        Assert.Equal((int)testCase.InputData.Gender, updatedPerformer.Gender);
        Assert.Equal(testCase.InputData.PassportNumber, updatedPerformer.PassportNumber);
        Assert.Equal(testCase.InputData.PassportSeries, updatedPerformer.PassportSeries);
        Assert.Equal(testCase.InputData.PassportIssuePlace, updatedPerformer.PassportIssuePlace);
        Assert.Equal(testCase.InputData.PassportIssueDate, updatedPerformer.PassportIssueDate);
        Assert.Equal(testCase.InputData.PassportDepartmentCode, updatedPerformer.PassportDepartmentCode);
        Assert.Equal(testCase.InputData.PassportBirthPlace, updatedPerformer.PassportBirthPlace);
        Assert.Equal(testCase.InputData.PassportBirthDate, updatedPerformer.PassportBirthDate);
        Assert.Equal(testCase.InputData.PassportRegistrationPlace, updatedPerformer.PassportRegistrationPlace);

        // Возвращается ИД новой версии, полученный от репозитория.
        Assert.Equal(newVersionId, result);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.UpdateAsync"/> не обновляет исполнителя
    /// договоров при некорректных входных данных: ошибка относится к ожидаемому полю,
    /// а репозиторий не вызывается.
    /// </summary>
    [Theory]
    [MemberData(nameof(UpdateAsyncTestCases.UnSuccessTestCases),
                MemberType = typeof(UpdateAsyncTestCases))]
    public async Task FailsForInvalidInput(PerformerUpdationInvalidCase testCase)
    {
        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.PerformerRepositoryMock.Reset();

        // Act:
        var exception = await Assert.ThrowsAnyAsync<Exception>(
            async () => await _fixture.PerformerService.UpdateAsync(testCase.InputData));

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
            p => p.UpdateAsync(It.IsAny<PerformerEntity>()), Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.UpdateAsync"/> выбрасывает
    /// <see cref="DataNotFoundException"/>, если исполнитель договоров не найден.
    /// </summary>
    [Fact]
    public async Task FailsWhenPerformerNotFound()
    {
        // Arrange:
        var model = new PerformerUpdationModel
        {
            Id = Guid.NewGuid(),
            Editor = "Editor1",
            Snils = "11223344595",
            Surname = "Ivanov",
            Name = "Ivan",
            Patronymic = "Ivanovich",
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = "ОУФМС России",
            PassportIssueDate = new DateOnly(2010, 5, 10),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = "г. Москва",
            PassportBirthDate = new DateOnly(1990, 3, 15),
            PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
        };

        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.PerformerRepositoryMock.Reset();
        _fixture.PerformerRepositoryMock.Setup(p => p.GetByIdAsync(It.IsAny<Guid>()))
                                       .ReturnsAsync((PerformerEntity?)null);

        // Act & Assert:
        await Assert.ThrowsAsync<DataNotFoundException>(
            async () => await _fixture.PerformerService.UpdateAsync(model));

        _fixture.PerformerRepositoryMock.Verify(
            p => p.UpdateAsync(It.IsAny<PerformerEntity>()), Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.UpdateAsync"/> выбрасывает
    /// <see cref="ConflictException"/>, если исполнитель договоров не является текущей версией
    /// (уже был изменён, <c>EditDate</c> заполнен).
    /// </summary>
    [Fact]
    public async Task FailsWhenPerformerNotCurrent()
    {
        // Arrange:
        var model = new PerformerUpdationModel
        {
            Id = Guid.NewGuid(),
            Editor = "Editor1",
            Snils = "11223344595",
            Surname = "Ivanov",
            Name = "Ivan",
            Patronymic = "Ivanovich",
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = "ОУФМС России",
            PassportIssueDate = new DateOnly(2010, 5, 10),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = "г. Москва",
            PassportBirthDate = new DateOnly(1990, 3, 15),
            PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
        };

        var outdatedPerformer = new PerformerEntity
        {
            Id = model.Id,
            EntityId = model.Id,
            CreateDate = DateTimeOffset.UtcNow.AddDays(-1),
            EditDate = DateTimeOffset.UtcNow,
            Creator = "Creator1",
            Editor = "Editor0",
            Snils = model.Snils,
            Inn = model.Inn,
            Surname = model.Surname,
            Name = model.Name,
            Patronymic = model.Patronymic,
            Gender = (int)model.Gender,
            PassportNumber = model.PassportNumber,
            PassportSeries = model.PassportSeries,
            PassportIssuePlace = model.PassportIssuePlace,
            PassportIssueDate = model.PassportIssueDate,
            PassportDepartmentCode = model.PassportDepartmentCode,
            PassportBirthPlace = model.PassportBirthPlace,
            PassportBirthDate = model.PassportBirthDate,
            PassportRegistrationPlace = model.PassportRegistrationPlace
        };

        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.PerformerRepositoryMock.Reset();
        _fixture.PerformerRepositoryMock.Setup(p => p.GetByIdAsync(It.IsAny<Guid>()))
                                       .ReturnsAsync(outdatedPerformer);

        // Act & Assert:
        await Assert.ThrowsAsync<ConflictException>(
            async () => await _fixture.PerformerService.UpdateAsync(model));

        _fixture.PerformerRepositoryMock.Verify(
            p => p.UpdateAsync(It.IsAny<PerformerEntity>()), Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.UpdateAsync"/> выбрасывает
    /// <see cref="BusinessRuleException"/>, если данные исполнителя договоров не изменились:
    /// новая версия не создаётся и репозиторий не вызывается.
    /// </summary>
    [Fact]
    public async Task FailsWhenDataNotChanged()
    {
        // Arrange:
        var model = new PerformerUpdationModel
        {
            Id = Guid.NewGuid(),
            Editor = "Editor1",
            Snils = "11223344595",
            Surname = "Ivanova",
            Name = "Polina",
            Patronymic = "Mihaylovna",
            Gender = GenderEnum.Female,
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = "ОУФМС России",
            PassportIssueDate = new DateOnly(2010, 5, 10),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = "г. Москва",
            PassportBirthDate = new DateOnly(1990, 3, 15),
            PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
        };

        // Сохранённая версия полностью совпадает с входной моделью.
        var existingPerformer = new PerformerEntity
        {
            Id = model.Id,
            EntityId = model.Id,
            CreateDate = DateTimeOffset.UtcNow.AddDays(-1),
            Creator = "Creator1",
            Snils = model.Snils,
            Surname = model.Surname,
            Name = model.Name,
            Patronymic = model.Patronymic,
            Gender = (int)model.Gender,
            PassportNumber = model.PassportNumber,
            PassportSeries = model.PassportSeries,
            PassportIssuePlace = model.PassportIssuePlace,
            PassportIssueDate = model.PassportIssueDate,
            PassportDepartmentCode = model.PassportDepartmentCode,
            PassportBirthPlace = model.PassportBirthPlace,
            PassportBirthDate = model.PassportBirthDate,
            PassportRegistrationPlace = model.PassportRegistrationPlace
        };

        // Arrange: фикстура класса общая, поэтому очищаем историю вызовов предыдущих тестов.
        _fixture.PerformerRepositoryMock.Reset();
        _fixture.PerformerRepositoryMock.Setup(p => p.GetByIdAsync(It.IsAny<Guid>()))
                                       .ReturnsAsync(existingPerformer);

        // Act & Assert:
        await Assert.ThrowsAsync<BusinessRuleException>(
            async () => await _fixture.PerformerService.UpdateAsync(model));

        _fixture.PerformerRepositoryMock.Verify(
            p => p.UpdateAsync(It.IsAny<PerformerEntity>()), Times.Never);
    }

    /// <summary>
    /// Проверяет, что метод <see cref="IPerformerService.UpdateAsync"/> выбрасывает
    /// <see cref="ArgumentNullException"/> при передаче <see langword="null"/>.
    /// </summary>
    [Fact]
    public async Task ThrowsForNullModel()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            async () => await _fixture.PerformerService.UpdateAsync(null!));
    }
}
using Infrastructure.Testing.Common;
using Infrastructure.Testing.TestCases;
using RM.BLL.Abstractions.Enums;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Tests.TestSupport.Constants;
using RM.DAL.Abstractions.Entities;

namespace RM.BLL.Tests.Services.PerformerService.UpdateAsync;

/// <summary>
/// Сценарий неуспешного обновления исполнителя договоров.
/// </summary>
public sealed class PerformerUpdationInvalidCase
{
    /// <summary>
    /// Получает или задаёт номер сценария.
    /// </summary>
    public int ScenarioNumber { get; init; }

    /// <summary>
    /// Получает или задаёт описание сценария.
    /// </summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Получает или задаёт входные данные.
    /// </summary>
    public PerformerUpdationModel InputData { get; init; } = new();

    /// <summary>
    /// Получает или задаёт имя поля, по которому ожидается ошибка валидации.
    /// </summary>
    public string ExpectedFieldName { get; init; } = string.Empty;
}

/// <summary>
/// Набор тестовых сценариев для проверки метода <see cref="IPerformerService.UpdateAsync"/>.
/// </summary>
public static class UpdateAsyncTestCases
{
    /// <summary>
    /// Получает сценарии успешного выполнения метода <see cref="IPerformerService.UpdateAsync"/>.
    /// </summary>
    public static TheoryData<TestCaseInputWithStubs<PerformerUpdationModel>> SuccessTestCases
    {
        get
        {
            var theoryData = new TheoryData<TestCaseInputWithStubs<PerformerUpdationModel>>
            {
                new() {
                    ScenarioNumber = 1,
                    Description = "Проверка успешного обновления исполнителя договоров с указанием ИНН.",
                    InputData = CreatePerformerUpdationModel("11223344595", "123456789012", GenderEnum.Male),
                    StubOutputs = CreateGetByIdAsyncStubOutputs(
                        CreatePerformerUpdationModel("11223344595", "123456789012", GenderEnum.Male))
                },
                new() {
                    ScenarioNumber = 2,
                    Description = "Проверка успешного обновления исполнителя договоров без указания ИНН.",
                    InputData = CreatePerformerUpdationModel("11223344596", null, GenderEnum.Female),
                    StubOutputs = CreateGetByIdAsyncStubOutputs(
                        CreatePerformerUpdationModel("11223344596", null, GenderEnum.Female))
                },
                new() {
                    ScenarioNumber = 3,
                    Description = "Проверка успешного обновления с пустой строкой в ИНН (необязательное поле).",
                    InputData = CreatePerformerUpdationModel("11223344597", string.Empty, GenderEnum.Male),
                    StubOutputs = CreateGetByIdAsyncStubOutputs(
                        CreatePerformerUpdationModel("11223344597", string.Empty, GenderEnum.Male))
                },
                new() {
                    ScenarioNumber = 4,
                    Description = "Проверка успешного обновления с максимально допустимыми длинами строковых полей.",
                    InputData = CreateMaxLengthPerformerUpdationModel(),
                    StubOutputs = CreateGetByIdAsyncStubOutputs(CreateMaxLengthPerformerUpdationModel())
                }
            };

            return theoryData;
        }
    }

    /// <summary>
    /// Получает сценарии неуспешного выполнения метода <see cref="IPerformerService.UpdateAsync"/>.
    /// </summary>
    public static TheoryData<PerformerUpdationInvalidCase> UnSuccessTestCases
    {
        get
        {
            var theoryData = new TheoryData<PerformerUpdationInvalidCase>
            {
                // Обязательность полей.
                CreateInvalidCase(1, "Пустой ИД исполнителя.",
                    p => p.Id = Guid.Empty, nameof(PerformerUpdationModel.Id)),
                CreateInvalidCase(2, "Пустой редактор.",
                    p => p.Editor = string.Empty, nameof(PerformerUpdationModel.Editor)),
                CreateInvalidCase(3, "Пустой СНИЛС.",
                    p => p.Snils = string.Empty, nameof(PerformerUpdationModel.Snils)),
                CreateInvalidCase(4, "Пустая фамилия.",
                    p => p.Surname = string.Empty, nameof(PerformerUpdationModel.Surname)),
                CreateInvalidCase(5, "Пустое имя.",
                    p => p.Name = string.Empty, nameof(PerformerUpdationModel.Name)),
                CreateInvalidCase(6, "Пустое отчество.",
                    p => p.Patronymic = string.Empty, nameof(PerformerUpdationModel.Patronymic)),
                CreateInvalidCase(7, "Пустая серия паспорта.",
                    p => p.PassportSeries = string.Empty, nameof(PerformerUpdationModel.PassportSeries)),
                CreateInvalidCase(8, "Пустой номер паспорта.",
                    p => p.PassportNumber = string.Empty, nameof(PerformerUpdationModel.PassportNumber)),
                CreateInvalidCase(9, "Пустое место выдачи паспорта.",
                    p => p.PassportIssuePlace = string.Empty, nameof(PerformerUpdationModel.PassportIssuePlace)),
                CreateInvalidCase(10, "Пустой код подразделения паспорта.",
                    p => p.PassportDepartmentCode = string.Empty, nameof(PerformerUpdationModel.PassportDepartmentCode)),
                CreateInvalidCase(11, "Пустое место рождения.",
                    p => p.PassportBirthPlace = string.Empty, nameof(PerformerUpdationModel.PassportBirthPlace)),
                CreateInvalidCase(12, "Пустое место регистрации.",
                    p => p.PassportRegistrationPlace = string.Empty, nameof(PerformerUpdationModel.PassportRegistrationPlace)),

                // Допустимые длины (границы сверху).
                CreateInvalidCase(13, "Длина редактора больше 255 символов.",
                    p => p.Editor = new string('e', 256), nameof(PerformerUpdationModel.Editor)),
                CreateInvalidCase(14, "Длина фамилии больше 250 символов.",
                    p => p.Surname = new string('s', 251), nameof(PerformerUpdationModel.Surname)),
                CreateInvalidCase(15, "Длина имени больше 250 символов.",
                    p => p.Name = new string('n', 251), nameof(PerformerUpdationModel.Name)),
                CreateInvalidCase(16, "Длина отчества больше 250 символов.",
                    p => p.Patronymic = new string('p', 251), nameof(PerformerUpdationModel.Patronymic)),
                CreateInvalidCase(17, "Длина места выдачи паспорта больше 500 символов.",
                    p => p.PassportIssuePlace = new string('i', 501), nameof(PerformerUpdationModel.PassportIssuePlace)),
                CreateInvalidCase(18, "Длина места рождения больше 500 символов.",
                    p => p.PassportBirthPlace = new string('b', 501), nameof(PerformerUpdationModel.PassportBirthPlace)),
                CreateInvalidCase(19, "Длина места регистрации больше 500 символов.",
                    p => p.PassportRegistrationPlace = new string('r', 501), nameof(PerformerUpdationModel.PassportRegistrationPlace)),

                // Фиксированные длины (char(N) в БД).
                CreateInvalidCase(20, "Длина СНИЛС меньше 11 символов.",
                    p => p.Snils = "12345", nameof(PerformerUpdationModel.Snils)),
                CreateInvalidCase(21, "Длина СНИЛС больше 11 символов.",
                    p => p.Snils = "112233445951", nameof(PerformerUpdationModel.Snils)),
                CreateInvalidCase(22, "Длина ИНН меньше 12 символов.",
                    p => p.Inn = "12345", nameof(PerformerUpdationModel.Inn)),
                CreateInvalidCase(23, "Длина ИНН больше 12 символов.",
                    p => p.Inn = "1234567890123", nameof(PerformerUpdationModel.Inn)),
                CreateInvalidCase(24, "Длина серии паспорта меньше 4 символов.",
                    p => p.PassportSeries = "123", nameof(PerformerUpdationModel.PassportSeries)),
                CreateInvalidCase(25, "Длина серии паспорта больше 4 символов.",
                    p => p.PassportSeries = "12345", nameof(PerformerUpdationModel.PassportSeries)),
                CreateInvalidCase(26, "Длина номера паспорта меньше 6 символов.",
                    p => p.PassportNumber = "123", nameof(PerformerUpdationModel.PassportNumber)),
                CreateInvalidCase(27, "Длина номера паспорта больше 6 символов.",
                    p => p.PassportNumber = "1234567", nameof(PerformerUpdationModel.PassportNumber)),
                CreateInvalidCase(28, "Длина кода подразделения меньше 6 символов.",
                    p => p.PassportDepartmentCode = "123", nameof(PerformerUpdationModel.PassportDepartmentCode)),
                CreateInvalidCase(29, "Длина кода подразделения больше 6 символов.",
                    p => p.PassportDepartmentCode = "1234567", nameof(PerformerUpdationModel.PassportDepartmentCode)),

                // Перечисление и даты.
                CreateInvalidCase(30, "Недопустимое значение пола.",
                    p => p.Gender = (GenderEnum)99, nameof(PerformerUpdationModel.Gender)),
                CreateInvalidCase(31, "Дата рождения в будущем.",
                    p => p.PassportBirthDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1), nameof(PerformerUpdationModel.PassportBirthDate)),
                CreateInvalidCase(32, "Дата выдачи паспорта в будущем.",
                    p => p.PassportIssueDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1), nameof(PerformerUpdationModel.PassportIssueDate)),
                CreateInvalidCase(33, "Дата выдачи паспорта раньше даты рождения.",
                    p => p.PassportIssueDate = p.PassportBirthDate.AddDays(-1), nameof(PerformerUpdationModel.PassportIssueDate))
            };

            return theoryData;
        }
    }

    /// <summary>
    /// Создаёт заглушку результата метода <c>GetByIdAsync</c> репозитория исполнителей договоров.
    /// </summary>
    /// <param name="model">Модель обновления исполнителя договоров.</param>
    /// <returns>Словарь заглушек для сценария.</returns>
    private static Dictionary<StubOutputKey, StubOutput> CreateGetByIdAsyncStubOutputs(
        PerformerUpdationModel model) =>
        new()
        {
            [new StubOutputKey(RepositoryMethodNames.PerformerRepository.GetByIdAsync,
                StubSequenceConstants.First)] = new StubOutput
            {
                OutputData = CreateExistingPerformerEntity(model),
                ExpectedType = typeof(PerformerEntity)
            }
        };

    /// <summary>
    /// Создаёт сущность исполнителя договоров, возвращаемую методом <c>GetByIdAsync</c>.
    /// </summary>
    /// <remarks>
    /// Сохранённая версия намеренно отличается от входной модели (фамилия) —
    /// иначе обновление считается изменением данных и не отклоняется бизнес-правилом.
    /// </remarks>
    /// <param name="model">Модель обновления исполнителя договоров.</param>
    /// <returns>Сущность исполнителя договоров.</returns>
    private static PerformerEntity CreateExistingPerformerEntity(PerformerUpdationModel model) =>
        new()
        {
            Id = model.Id,
            EntityId = model.Id,
            CreateDate = DateTimeOffset.UtcNow,
            Creator = "Creator1",
            Editor = model.Editor,
            Snils = model.Snils,
            Inn = model.Inn,
            Surname = "Petrova",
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

    /// <summary>
    /// Создаёт некорректный сценарий обновления исполнителя договоров.
    /// </summary>
    /// <param name="scenarioNumber">Номер сценария.</param>
    /// <param name="description">Описание сценария.</param>
    /// <param name="breakModel">Действие, делающее модель некорректной.</param>
    /// <param name="expectedFieldName">Имя поля, по которому ожидается ошибка валидации.</param>
    /// <returns>Тестовый сценарий.</returns>
    private static PerformerUpdationInvalidCase CreateInvalidCase(
        int scenarioNumber,
        string description,
        Action<PerformerUpdationModel> breakModel,
        string expectedFieldName)
    {
        var model = CreatePerformerUpdationModel("11223344595", "123456789012", GenderEnum.Male);
        breakModel(model);

        return new()
        {
            ScenarioNumber = scenarioNumber,
            Description = description,
            InputData = model,
            ExpectedFieldName = expectedFieldName
        };
    }

    /// <summary>
    /// Создаёт модель обновления исполнителя договоров с максимально допустимыми длинами строковых полей.
    /// </summary>
    /// <returns>Модель обновления исполнителя договоров.</returns>
    private static PerformerUpdationModel CreateMaxLengthPerformerUpdationModel() =>
        new()
        {
            Id = Guid.NewGuid(),
            Editor = new string('e', 255),
            Snils = "11223344595",
            Inn = "123456789012",
            Surname = new string('s', 250),
            Name = new string('n', 250),
            Patronymic = new string('p', 250),
            Gender = GenderEnum.Female,
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = new string('i', 500),
            PassportIssueDate = new DateOnly(2010, 5, 10),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = new string('b', 500),
            PassportBirthDate = new DateOnly(1990, 3, 15),
            PassportRegistrationPlace = new string('r', 500)
        };

    /// <summary>
    /// Создаёт модель обновления исполнителя договоров.
    /// </summary>
    /// <param name="snils">СНИЛС исполнителя.</param>
    /// <param name="inn">ИНН исполнителя.</param>
    /// <param name="gender">Пол исполнителя.</param>
    /// <returns>Модель обновления исполнителя договоров.</returns>
    private static PerformerUpdationModel CreatePerformerUpdationModel(
        string snils,
        string? inn,
        GenderEnum gender) =>
        new()
        {
            Id = Guid.NewGuid(),
            Editor = "Editor1",
            Snils = snils,
            Inn = inn,
            Surname = "Ivanov",
            Name = "Ivan",
            Patronymic = "Ivanovich",
            Gender = gender,
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = "ОУФМС России",
            PassportIssueDate = new DateOnly(2010, 5, 10),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = "г. Москва",
            PassportBirthDate = new DateOnly(1990, 3, 15),
            PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
        };
}
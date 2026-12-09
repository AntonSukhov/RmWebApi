using Infrastructure.Testing.Common;
using Infrastructure.Testing.TestCases;
using RM.BLL.Abstractions.Enums;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;

namespace RM.BLL.Tests.Services.PerformerService.CreateAsync;

/// <summary>
/// Сценарий неуспешного создания исполнителя договоров.
/// </summary>
public sealed class PerformerCreationInvalidCase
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
    public PerformerCreationModel InputData { get; init; } = new();

    /// <summary>
    /// Получает или задаёт имя поля, по которому ожидается ошибка валидации.
    /// </summary>
    public string ExpectedFieldName { get; init; } = string.Empty;
}

/// <summary>
/// Набор тестовых сценариев для проверки метода <see cref="IPerformerService.CreateAsync"/>.
/// </summary>
public static class CreateAsyncTestCases
{
    /// <summary>
    /// Получает сценарии успешного выполнения метода <see cref="IPerformerService.CreateAsync"/>.
    /// </summary>
    public static TheoryData<TestCaseInputWithStubs<PerformerCreationModel>> SuccessTestCases
    {
        get
        {
            var theoryData = new TheoryData<TestCaseInputWithStubs<PerformerCreationModel>>
            {
                new() {
                    ScenarioNumber = 1,
                    Description = "Проверка успешного создания исполнителя договоров с указанием ИНН.",
                    InputData = CreatePerformerCreationModel("11223344595", "123456789012", GenderEnum.Male),
                    StubOutputs = new Dictionary<StubOutputKey, StubOutput>()
                },
                new() {
                    ScenarioNumber = 2,
                    Description = "Проверка успешного создания исполнителя договоров без указания ИНН.",
                    InputData = CreatePerformerCreationModel("11223344596", null, GenderEnum.Female),
                    StubOutputs = new Dictionary<StubOutputKey, StubOutput>()
                },
                new() {
                    ScenarioNumber = 3,
                    Description = "Проверка успешного создания с пустой строкой в ИНН (необязательное поле).",
                    InputData = CreatePerformerCreationModel("11223344597", string.Empty, GenderEnum.Male),
                    StubOutputs = new Dictionary<StubOutputKey, StubOutput>()
                },
                new() {
                    ScenarioNumber = 4,
                    Description = "Проверка успешного создания с максимально допустимыми длинами строковых полей.",
                    InputData = CreateMaxLengthPerformerCreationModel(),
                    StubOutputs = new Dictionary<StubOutputKey, StubOutput>()
                }
            };

            return theoryData;
        }
    }

    /// <summary>
    /// Получает сценарии неуспешного выполнения метода <see cref="IPerformerService.CreateAsync"/>.
    /// </summary>
    public static TheoryData<PerformerCreationInvalidCase> UnSuccessTestCases
    {
        get
        {
            var theoryData = new TheoryData<PerformerCreationInvalidCase>
            {
                // Обязательность полей.
                CreateInvalidCase(1, "Пустой создатель.",
                    p => p.Creator = string.Empty, nameof(PerformerCreationModel.Creator)),
                CreateInvalidCase(2, "Пустой СНИЛС.",
                    p => p.Snils = string.Empty, nameof(PerformerCreationModel.Snils)),
                CreateInvalidCase(3, "Пустая фамилия.",
                    p => p.Surname = string.Empty, nameof(PerformerCreationModel.Surname)),
                CreateInvalidCase(4, "Пустое имя.",
                    p => p.Name = string.Empty, nameof(PerformerCreationModel.Name)),
                CreateInvalidCase(5, "Пустое отчество.",
                    p => p.Patronymic = string.Empty, nameof(PerformerCreationModel.Patronymic)),
                CreateInvalidCase(6, "Пустая серия паспорта.",
                    p => p.PassportSeries = string.Empty, nameof(PerformerCreationModel.PassportSeries)),
                CreateInvalidCase(7, "Пустой номер паспорта.",
                    p => p.PassportNumber = string.Empty, nameof(PerformerCreationModel.PassportNumber)),
                CreateInvalidCase(8, "Пустое место выдачи паспорта.",
                    p => p.PassportIssuePlace = string.Empty, nameof(PerformerCreationModel.PassportIssuePlace)),
                CreateInvalidCase(9, "Пустой код подразделения паспорта.",
                    p => p.PassportDepartmentCode = string.Empty, nameof(PerformerCreationModel.PassportDepartmentCode)),
                CreateInvalidCase(10, "Пустое место рождения.",
                    p => p.PassportBirthPlace = string.Empty, nameof(PerformerCreationModel.PassportBirthPlace)),
                CreateInvalidCase(11, "Пустое место регистрации.",
                    p => p.PassportRegistrationPlace = string.Empty, nameof(PerformerCreationModel.PassportRegistrationPlace)),

                // Допустимые длины (границы сверху).
                CreateInvalidCase(12, "Длина создателя больше 255 символов.",
                    p => p.Creator = new string('c', 256), nameof(PerformerCreationModel.Creator)),
                CreateInvalidCase(13, "Длина фамилии больше 250 символов.",
                    p => p.Surname = new string('s', 251), nameof(PerformerCreationModel.Surname)),
                CreateInvalidCase(14, "Длина имени больше 250 символов.",
                    p => p.Name = new string('n', 251), nameof(PerformerCreationModel.Name)),
                CreateInvalidCase(15, "Длина отчества больше 250 символов.",
                    p => p.Patronymic = new string('p', 251), nameof(PerformerCreationModel.Patronymic)),
                CreateInvalidCase(16, "Длина места выдачи паспорта больше 500 символов.",
                    p => p.PassportIssuePlace = new string('i', 501), nameof(PerformerCreationModel.PassportIssuePlace)),
                CreateInvalidCase(17, "Длина места рождения больше 500 символов.",
                    p => p.PassportBirthPlace = new string('b', 501), nameof(PerformerCreationModel.PassportBirthPlace)),
                CreateInvalidCase(18, "Длина места регистрации больше 500 символов.",
                    p => p.PassportRegistrationPlace = new string('r', 501), nameof(PerformerCreationModel.PassportRegistrationPlace)),

                // Фиксированные длины (char(N) в БД).
                CreateInvalidCase(19, "Длина СНИЛС меньше 11 символов.",
                    p => p.Snils = "12345", nameof(PerformerCreationModel.Snils)),
                CreateInvalidCase(20, "Длина СНИЛС больше 11 символов.",
                    p => p.Snils = "112233445951", nameof(PerformerCreationModel.Snils)),
                CreateInvalidCase(21, "Длина ИНН меньше 12 символов.",
                    p => p.Inn = "12345", nameof(PerformerCreationModel.Inn)),
                CreateInvalidCase(22, "Длина ИНН больше 12 символов.",
                    p => p.Inn = "1234567890123", nameof(PerformerCreationModel.Inn)),
                CreateInvalidCase(23, "Длина серии паспорта меньше 4 символов.",
                    p => p.PassportSeries = "123", nameof(PerformerCreationModel.PassportSeries)),
                CreateInvalidCase(24, "Длина серии паспорта больше 4 символов.",
                    p => p.PassportSeries = "12345", nameof(PerformerCreationModel.PassportSeries)),
                CreateInvalidCase(25, "Длина номера паспорта меньше 6 символов.",
                    p => p.PassportNumber = "123", nameof(PerformerCreationModel.PassportNumber)),
                CreateInvalidCase(26, "Длина номера паспорта больше 6 символов.",
                    p => p.PassportNumber = "1234567", nameof(PerformerCreationModel.PassportNumber)),
                CreateInvalidCase(27, "Длина кода подразделения меньше 6 символов.",
                    p => p.PassportDepartmentCode = "123", nameof(PerformerCreationModel.PassportDepartmentCode)),
                CreateInvalidCase(28, "Длина кода подразделения больше 6 символов.",
                    p => p.PassportDepartmentCode = "1234567", nameof(PerformerCreationModel.PassportDepartmentCode)),

                // Перечисление и даты.
                CreateInvalidCase(29, "Недопустимое значение пола.",
                    p => p.Gender = (GenderEnum)99, nameof(PerformerCreationModel.Gender)),
                CreateInvalidCase(30, "Дата рождения в будущем.",
                    p => p.PassportBirthDate = DateTime.UtcNow.AddDays(1), nameof(PerformerCreationModel.PassportBirthDate)),
                CreateInvalidCase(31, "Дата выдачи паспорта в будущем.",
                    p => p.PassportIssueDate = DateTime.UtcNow.AddDays(1), nameof(PerformerCreationModel.PassportIssueDate)),
                CreateInvalidCase(32, "Дата выдачи паспорта раньше даты рождения.",
                    p => p.PassportIssueDate = p.PassportBirthDate.AddDays(-1), nameof(PerformerCreationModel.PassportIssueDate))
            };

            return theoryData;
        }
    }

    /// <summary>
    /// Создаёт некорректный сценарий создания исполнителя договоров.
    /// </summary>
    /// <param name="scenarioNumber">Номер сценария.</param>
    /// <param name="description">Описание сценария.</param>
    /// <param name="breakModel">Действие, делающее модель некорректной.</param>
    /// <param name="expectedFieldName">Имя поля, по которому ожидается ошибка валидации.</param>
    /// <returns>Тестовый сценарий.</returns>
    private static PerformerCreationInvalidCase CreateInvalidCase(
        int scenarioNumber,
        string description,
        Action<PerformerCreationModel> breakModel,
        string expectedFieldName)
    {
        var model = CreatePerformerCreationModel("11223344595", "123456789012", GenderEnum.Male);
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
    /// Создаёт модель создания исполнителя договоров с максимально допустимыми длинами строковых полей.
    /// </summary>
    /// <returns>Модель создания исполнителя договоров.</returns>
    private static PerformerCreationModel CreateMaxLengthPerformerCreationModel() =>
        new()
        {
            Creator = new string('c', 255),
            Snils = "11223344595",
            Inn = "123456789012",
            Surname = new string('s', 250),
            Name = new string('n', 250),
            Patronymic = new string('p', 250),
            Gender = GenderEnum.Female,
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = new string('i', 500),
            PassportIssueDate = new DateTime(2010, 5, 10, 0, 0, 0, DateTimeKind.Utc),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = new string('b', 500),
            PassportBirthDate = new DateTime(1990, 3, 15, 0, 0, 0, DateTimeKind.Utc),
            PassportRegistrationPlace = new string('r', 500)
        };

    /// <summary>
    /// Создаёт модель создания исполнителя договоров.
    /// </summary>
    /// <param name="snils">СНИЛС исполнителя.</param>
    /// <param name="inn">ИНН исполнителя.</param>
    /// <param name="gender">Пол исполнителя.</param>
    /// <returns>Модель создания исполнителя договоров.</returns>
    private static PerformerCreationModel CreatePerformerCreationModel(
        string snils,
        string? inn,
        GenderEnum gender) =>
        new()
        {
            Creator = "Creator1",
            Snils = snils,
            Inn = inn,
            Surname = "Ivanov",
            Name = "Ivan",
            Patronymic = "Ivanovich",
            Gender = gender,
            PassportNumber = "123456",
            PassportSeries = "1234",
            PassportIssuePlace = "ОУФМС России",
            PassportIssueDate = new DateTime(2010, 5, 10, 0, 0, 0, DateTimeKind.Utc),
            PassportDepartmentCode = "123456",
            PassportBirthPlace = "г. Москва",
            PassportBirthDate = new DateTime(1990, 3, 15, 0, 0, 0, DateTimeKind.Utc),
            PassportRegistrationPlace = "г. Москва, ул. Ленина, д. 1"
        };
}

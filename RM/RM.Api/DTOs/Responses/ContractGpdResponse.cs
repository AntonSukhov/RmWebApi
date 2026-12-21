using System;

namespace RM.Api.DTOs.Responses;

/// <summary>
/// Ответ, представляющий договор ГПД.
/// </summary>
public class ContractGpdResponse
{
    /// <summary>
    /// Получает или задает ИД договора ГПД.
    /// </summary>
    /// <value>
    /// ИД договора ГПД.
    /// </value>
    public Guid Id { get; set; }

    /// <summary>
    /// Получает или задает номер договора ГПД.
    /// </summary>
    /// <value>
    /// Номер договора ГПД.
    /// </value>
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает дату подписания договора ГПД.
    /// </summary>
    /// <value>
    /// Дата подписания договора ГПД.
    /// </value>
    public DateTime SigningDate { get; set; }

    /// <summary>
    /// Получает или задает дату принятия договора ГПД.
    /// </summary>
    /// <value>
    /// Дата принятия договора ГПД или <see langword="null"/>, если не задана.
    /// </value>
    public DateTime? HoldingDate { get; set; }

    /// <summary>
    /// Получает или задает дату доверенности договора ГПД.
    /// </summary>
    /// <value>
    /// Дата доверенности договора ГПД.
    /// </value>
    public DateTime ProxyDate { get; set; }

    /// <summary>
    /// Получает или задает сумму платежа по договору ГПД.
    /// </summary>
    /// <value>
    /// Сумма платежа по договору ГПД.
    /// </value>
    public decimal PaymentSum { get; set; }

    /// <summary>
    /// Получает или задает ИД исполнителя договора ГПД.
    /// </summary>
    /// <value>
    /// ИД исполнителя договора ГПД.
    /// </value>
    public Guid PerformerId { get; set; }

    /// <summary>
    /// Получает или задает ИД магазина договора ГПД.
    /// </summary>
    /// <value>
    /// ИД магазина договора ГПД.
    /// </value>
    public int ShopId { get; set; }

    /// <summary>
    /// Получает или задает название магазина договора ГПД.
    /// </summary>
    /// <value>
    /// Название магазина договора ГПД или <see langword="null"/>, если не задано.
    /// </value>
    public string? ShopName { get; set; }

    /// <summary>
    /// Получает или задает доверенное лицо договора ГПД.
    /// </summary>
    /// <value>
    /// Доверенное лицо договора ГПД или <see langword="null"/>, если не задано.
    /// </value>
    public string? Confidant { get; set; }

    /// <summary>
    /// Получает или задает ИД компании договора ГПД.
    /// </summary>
    /// <value>
    /// ИД компании договора ГПД.
    /// </value>
    public int CompanyId { get; set; }

    /// <summary>
    /// Получает или задает название компании договора ГПД.
    /// </summary>
    /// <value>
    /// Название компании договора ГПД.
    /// </value>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает адрес компании договора ГПД.
    /// </summary>
    /// <value>
    /// Адрес компании договора ГПД.
    /// </value>
    public string CompanyAddress { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает ИНН и КПП компании договора ГПД.
    /// </summary>
    /// <value>
    /// ИНН и КПП компании договора ГПД или <see langword="null"/>, если не заданы.
    /// </value>
    public string? CompanyInnAndKpp { get; set; }

    /// <summary>
    /// Получает или задает номер счета компании договора ГПД.
    /// </summary>
    /// <value>
    /// Номер счета компании договора ГПД или <see langword="null"/>, если не задан.
    /// </value>
    public string? CompanyAccountNumber { get; set; }

    /// <summary>
    /// Получает или задает банк компании договора ГПД.
    /// </summary>
    /// <value>
    /// Банк компании договора ГПД или <see langword="null"/>, если не задан.
    /// </value>
    public string? CompanyAccountBank { get; set; }

    /// <summary>
    /// Получает или задает корр. счет компании договора ГПД.
    /// </summary>
    /// <value>
    /// Корр. счет компании договора ГПД или <see langword="null"/>, если не задан.
    /// </value>
    public string? CompanyCorrespondentAccountNumber { get; set; }

    /// <summary>
    /// Получает или задает БИК компании договора ГПД.
    /// </summary>
    /// <value>
    /// БИК компании договора ГПД или <see langword="null"/>, если не задан.
    /// </value>
    public string? CompanyBik { get; set; }

    /// <summary>
    /// Получает или задает ОГРН компании договора ГПД.
    /// </summary>
    /// <value>
    /// ОГРН компании договора ГПД или <see langword="null"/>, если не задан.
    /// </value>
    public string? CompanyOgrn { get; set; }

    /// <summary>
    /// Получает или задает ИД связанного договора ГПД.
    /// </summary>
    /// <value>
    /// ИД связанного договора ГПД или <see langword="null"/>, если не задан.
    /// </value>
    public Guid? ContractGpdId { get; set; }

    /// <summary>
    /// Получает или задает адрес магазина договора ГПД.
    /// </summary>
    /// <value>
    /// Адрес магазина договора ГПД.
    /// </value>
    public string ShopAddress { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает дату начала договора ГПД.
    /// </summary>
    /// <value>
    /// Дата начала договора ГПД.
    /// </value>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Получает или задает дату окончания договора ГПД.
    /// </summary>
    /// <value>
    /// Дата окончания договора ГПД.
    /// </value>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Получает или задает дату платежа договора ГПД.
    /// </summary>
    /// <value>
    /// Дата платежа договора ГПД или <see langword="null"/>, если не задана.
    /// </value>
    public DateTime? PaymentDate { get; set; }

    /// <summary>
    /// Получает или задает место договора ГПД.
    /// </summary>
    /// <value>
    /// Место договора ГПД.
    /// </value>
    public string Place { get; set; } = string.Empty;

    /// <summary>
    /// Получает или задает признак получения оригинала договора ГПД.
    /// </summary>
    /// <value>
    /// Признак получения оригинала договора ГПД.
    /// </value>
    public bool OriginalReceived { get; set; }
}
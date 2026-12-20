using System;
using RM.BLL.Abstractions.Enums;

namespace RM.BLL.Abstractions.Models
{
    /// <summary>
    /// Модель обновления исполнителя договоров.
    /// </summary>
    public class PerformerUpdationModel
    {
        /// <summary>
        /// Получает или задаёт идентификатор обновляемого исполнителя.
        /// </summary>
        /// <value>
        /// Идентификатор обновляемого исполнителя.
        /// </value>
        public Guid Id { get; set; }

        /// <summary>
        /// Получает или задаёт редактора исполнителя.
        /// </summary>
        /// <value>
        /// Редактор исполнителя.
        /// </value>
        public string Editor { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт СНИЛС исполнителя.
        /// </summary>
        /// <value>
        /// СНИЛС исполнителя.
        /// </value>
        public string Snils { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт ИНН исполнителя.
        /// </summary>
        /// <value>
        /// ИНН исполнителя.
        /// </value>
        public string? Inn { get; set; }

        /// <summary>
        /// Получает или задаёт фамилию исполнителя.
        /// </summary>
        /// <value>
        /// Фамилия исполнителя.
        /// </value>
        public string Surname { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт имя исполнителя.
        /// </summary>
        /// <value>
        /// Имя исполнителя.
        /// </value>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт отчество исполнителя.
        /// </summary>
        /// <value>
        /// Отчество исполнителя.
        /// </value>
        public string Patronymic { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт пол исполнителя.
        /// </summary>
        /// <value>
        /// Пол исполнителя.
        /// </value>
        public GenderEnum Gender { get; set; }

        /// <summary>
        /// Получает или задаёт номер паспорта исполнителя.
        /// </summary>
        /// <value>
        /// Номер паспорта исполнителя.
        /// </value>
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт серию паспорта исполнителя.
        /// </summary>
        /// <value>
        /// Серия паспорта исполнителя.
        /// </value>
        public string PassportSeries { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт место выдачи паспорта исполнителя.
        /// </summary>
        /// <value>
        /// Место выдачи паспорта исполнителя.
        /// </value>
        public string PassportIssuePlace { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт дату выдачи паспорта исполнителя.
        /// </summary>
        /// <value>
        /// Дата выдачи паспорта исполнителя.
        /// </value>
        public DateOnly PassportIssueDate { get; set; }

        /// <summary>
        /// Получает или задаёт код подразделения паспорта исполнителя.
        /// </summary>
        /// <value>
        /// Код подразделения паспорта исполнителя.
        /// </value>
        public string PassportDepartmentCode { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт место рождения в паспорте исполнителя.
        /// </summary>
        /// <value>
        /// Место рождения в паспорте исполнителя.
        /// </value>
        public string PassportBirthPlace { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт дату рождения в паспорте исполнителя.
        /// </summary>
        /// <value>
        /// Дата рождения в паспорте исполнителя.
        /// </value>
        public DateOnly PassportBirthDate { get; set; }

        /// <summary>
        /// Получает или задаёт место регистрации в паспорте исполнителя.
        /// </summary>
        /// <value>
        /// Место регистрации в паспорте исполнителя.
        /// </value>
        public string PassportRegistrationPlace { get; set; } = string.Empty;
    }
}
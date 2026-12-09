using System;
using RM.Api.Enums;

namespace RM.Api.DTOs.Requests
{
    /// <summary>
    /// Запрос на создание исполнителя договоров.
    /// </summary>
    public class PerformerCreationRequest
    {
        /// <summary>
        /// Получает или задаёт создателя исполнителя.
        /// </summary>
        public string Creator { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт СНИЛС исполнителя.
        /// </summary>
        public string Snils { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт ИНН исполнителя.
        /// </summary>
        public string? Inn { get; set; }

        /// <summary>
        /// Получает или задаёт фамилию исполнителя.
        /// </summary>
        public string Surname { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт имя исполнителя.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт отчество исполнителя.
        /// </summary>
        public string Patronymic { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт пол исполнителя.
        /// </summary>
        public GenderEnum Gender { get; set; }

        /// <summary>
        /// Получает или задаёт номер паспорта исполнителя.
        /// </summary>
        public string PassportNumber { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт серию паспорта исполнителя.
        /// </summary>
        public string PassportSeries { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт место выдачи паспорта исполнителя.
        /// </summary>
        public string PassportIssuePlace { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт дату выдачи паспорта исполнителя.
        /// </summary>
        public DateTime PassportIssueDate { get; set; }

        /// <summary>
        /// Получает или задаёт код подразделения паспорта исполнителя.
        /// </summary>
        public string PassportDepartmentCode { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт место рождения в паспорте исполнителя.
        /// </summary>
        public string PassportBirthPlace { get; set; } = string.Empty;

        /// <summary>
        /// Получает или задаёт дату рождения в паспорте исполнителя.
        /// </summary>
        public DateTime PassportBirthDate { get; set; }

        /// <summary>
        /// Получает или задаёт место регистрации в паспорте исполнителя.
        /// </summary>
        public string PassportRegistrationPlace { get; set; } = string.Empty;
    }
}

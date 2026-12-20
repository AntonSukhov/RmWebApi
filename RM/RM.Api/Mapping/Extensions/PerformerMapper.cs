using System;
using RM.Api.DTOs.Requests;
using RM.Api.DTOs.Responses;
using RM.Api.Enums;

namespace RM.Api.Mapping.Extensions
{
    internal static class PerformerMapper
    {
        /// <summary>
        /// Преобразует <see cref="PerformerCreationRequest"/> в 
        /// <see cref="GeneratedApiClients.PerformerCreationRequest"/>.
        /// </summary>
        /// <param name="request">Запрос на создание исполнителя договоров.</param>
        /// <returns>Запрос на создание исполнителя договоров для внешнего API.</returns>
        public static GeneratedApiClients.PerformerCreationRequest ToPerformerCreationRequest(
            this PerformerCreationRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            return new GeneratedApiClients.PerformerCreationRequest
            {
                Creator = request.Creator ?? string.Empty,
                Snils = request.Snils ?? string.Empty,
                Inn = request.Inn,
                Surname = request.Surname ?? string.Empty,
                Name = request.Name ?? string.Empty,
                Patronymic = request.Patronymic ?? string.Empty,
                Gender = (GeneratedApiClients.GenderEnum)(int)request.Gender,
                PassportNumber = request.PassportNumber ?? string.Empty,
                PassportSeries = request.PassportSeries ?? string.Empty,
                PassportIssuePlace = request.PassportIssuePlace ?? string.Empty,
                PassportIssueDate = request.PassportIssueDate,
                PassportDepartmentCode = request.PassportDepartmentCode ?? string.Empty,
                PassportBirthPlace = request.PassportBirthPlace ?? string.Empty,
                PassportBirthDate = request.PassportBirthDate,
                PassportRegistrationPlace = request.PassportRegistrationPlace ?? string.Empty
            };
        }

        /// <summary>
        /// Преобразует <see cref="PerformerUpdationRequest"/> в 
        /// <see cref="GeneratedApiClients.PerformerUpdationRequest"/>.
        /// </summary>
        /// <param name="request">Запрос на обновление исполнителя договоров.</param>
        /// <returns>Запрос на обновление исполнителя договоров для внешнего API.</returns>
        public static GeneratedApiClients.PerformerUpdationRequest ToPerformerUpdationRequest(
            this PerformerUpdationRequest request)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            return new GeneratedApiClients.PerformerUpdationRequest
            {
                Id = request.Id,
                Editor = request.Editor ?? string.Empty,
                Snils = request.Snils ?? string.Empty,
                Inn = request.Inn,
                Surname = request.Surname ?? string.Empty,
                Name = request.Name ?? string.Empty,
                Patronymic = request.Patronymic ?? string.Empty,
                Gender = (GeneratedApiClients.GenderEnum)(int)request.Gender,
                PassportNumber = request.PassportNumber ?? string.Empty,
                PassportSeries = request.PassportSeries ?? string.Empty,
                PassportIssuePlace = request.PassportIssuePlace ?? string.Empty,
                PassportIssueDate = request.PassportIssueDate,
                PassportDepartmentCode = request.PassportDepartmentCode ?? string.Empty,
                PassportBirthPlace = request.PassportBirthPlace ?? string.Empty,
                PassportBirthDate = request.PassportBirthDate,
                PassportRegistrationPlace = request.PassportRegistrationPlace ?? string.Empty
            };
        }

        /// <summary>
        /// Преобразует <see cref="GeneratedApiClients.PerformerResponse"/> в <see cref="PerformerResponse"/>.
        /// </summary>
        /// <param name="performerResponse">Ответ исполнителя договоров из внешнего API.</param>
        /// <returns>Преобразованный объект <see cref="PerformerResponse"/>.</returns>
        public static PerformerResponse ToPerformerResponse (
            this GeneratedApiClients.PerformerResponse performerResponse)
        {
            if (performerResponse is null)
                throw new ArgumentNullException(nameof(performerResponse));

            return new PerformerResponse
            {
                Id = performerResponse.Id,
                EntityId = performerResponse.EntityId,
                CreateDate = performerResponse.CreateDate.UtcDateTime,
                EditDate = performerResponse.EditDate?.UtcDateTime,
                Creator = performerResponse.Creator ?? string.Empty,
                Editor = performerResponse.Editor,
                Snils = performerResponse.Snils ?? string.Empty,
                Inn = performerResponse.Inn,
                Surname = performerResponse.Surname ?? string.Empty,
                Name = performerResponse.Name ?? string.Empty,
                Patronymic = performerResponse.Patronymic ?? string.Empty,
                Gender = (GenderEnum)performerResponse.Gender,
                PassportNumber = performerResponse.PassportNumber ?? string.Empty,
                PassportSeries = performerResponse.PassportSeries ?? string.Empty,
                PassportIssuePlace = performerResponse.PassportIssuePlace ?? string.Empty,
                // Паспортные даты — календарные даты без времени: берём дату «как есть»,
                // без UtcDateTime, иначе для клиентов с TZ впереди UTC дата сдвинется на день назад.
                PassportIssueDate = performerResponse.PassportIssueDate.DateTime.Date,
                PassportDepartmentCode = performerResponse.PassportDepartmentCode ?? string.Empty,
                PassportBirthPlace = performerResponse.PassportBirthPlace ?? string.Empty,
                PassportBirthDate = performerResponse.PassportBirthDate.DateTime.Date,
                PassportRegistrationPlace = performerResponse.PassportRegistrationPlace ?? string.Empty,
            };
        }
    }
}
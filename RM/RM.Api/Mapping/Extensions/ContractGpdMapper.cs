using System;
using RM.Api.DTOs.Responses;

namespace RM.Api.Mapping.Extensions
{
    /// <summary>
    /// Маппер ответов договоров ГПД из сгенерированного клиента во внешние DTO.
    /// </summary>
    internal static class ContractGpdMapper
    {
        /// <summary>
        /// Преобразует <see cref="GeneratedApiClients.ContractGpdResponse"/> в <see cref="ContractGpdResponse"/>.
        /// </summary>
        /// <param name="contractGpdResponse">Ответ договора ГПД из внешнего API.</param>
        /// <returns>Преобразованный объект <see cref="ContractGpdResponse"/>.</returns>
        public static ContractGpdResponse ToContractGpdResponse(
            this GeneratedApiClients.ContractGpdResponse contractGpdResponse)
        {
            if (contractGpdResponse is null)
                throw new ArgumentNullException(nameof(contractGpdResponse));

            return new ContractGpdResponse
            {
                Id = contractGpdResponse.Id,
                Number = contractGpdResponse.Number ?? string.Empty,
                // Даты договора — календарные даты без времени: берём дату «как есть»,
                // без UtcDateTime, иначе для клиентов с TZ впереди UTC дата сдвинется на день назад.
                SigningDate = contractGpdResponse.SigningDate.DateTime.Date,
                HoldingDate = contractGpdResponse.HoldingDate?.DateTime.Date,
                ProxyDate = contractGpdResponse.ProxyDate.DateTime.Date,
                PaymentSum = (decimal)contractGpdResponse.PaymentSum,
                PerformerId = contractGpdResponse.PerformerId,
                ShopId = contractGpdResponse.ShopId,
                ShopName = contractGpdResponse.ShopName,
                Confidant = contractGpdResponse.Confidant,
                CompanyId = contractGpdResponse.CompanyId,
                CompanyName = contractGpdResponse.CompanyName ?? string.Empty,
                CompanyAddress = contractGpdResponse.CompanyAddress ?? string.Empty,
                CompanyInnAndKpp = contractGpdResponse.CompanyInnAndKpp,
                CompanyAccountNumber = contractGpdResponse.CompanyAccountNumber,
                CompanyAccountBank = contractGpdResponse.CompanyAccountBank,
                CompanyCorrespondentAccountNumber = contractGpdResponse.CompanyCorrespondentAccountNumber,
                CompanyBik = contractGpdResponse.CompanyBik,
                CompanyOgrn = contractGpdResponse.CompanyOgrn,
                ContractGpdId = contractGpdResponse.ContractGpdId,
                ShopAddress = contractGpdResponse.ShopAddress ?? string.Empty,
                StartDate = contractGpdResponse.StartDate.DateTime.Date,
                EndDate = contractGpdResponse.EndDate.DateTime.Date,
                PaymentDate = contractGpdResponse.PaymentDate?.DateTime.Date,
                Place = contractGpdResponse.Place ?? string.Empty,
                OriginalReceived = contractGpdResponse.OriginalReceived
            };
        }
    }
}
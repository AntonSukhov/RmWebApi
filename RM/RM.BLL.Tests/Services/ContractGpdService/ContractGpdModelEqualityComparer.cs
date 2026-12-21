using RM.BLL.Abstractions.Models;

namespace RM.BLL.Tests.Services.ContractGpdService;

 /// <summary>
 /// Пользовательский компаратор для сравнения объектов <see cref="ContractGpdModel"/>.
 /// </summary>
public class ContractGpdModelEqualityComparer : IEqualityComparer<ContractGpdModel?>
{
    /// <summary>
    /// Определяет равенство двух объектов <see cref="ContractGpdModel"/>.
    /// </summary>
    /// <param name="contractGpd1">Первый сравниваемый объект.</param>
    /// <param name="contractGpd2">Второй сравниваемый объект.</param>
    /// <returns><c>true</c>, если объекты равны; иначе <c>false</c>.</returns>
    public bool Equals(ContractGpdModel? contractGpd1, ContractGpdModel? contractGpd2)
    {
        if(ReferenceEquals(contractGpd1, contractGpd2))
            return true;

        if(contractGpd1 is null || contractGpd2 is null)
            return false;

        return  contractGpd1.Id == contractGpd2.Id &&
                contractGpd1.Number == contractGpd2.Number &&
                contractGpd1.SigningDate == contractGpd2.SigningDate &&
                contractGpd1.HoldingDate == contractGpd2.HoldingDate &&
                contractGpd1.ProxyDate == contractGpd2.ProxyDate &&
                contractGpd1.PaymentSum == contractGpd2.PaymentSum &&
                contractGpd1.PerformerId == contractGpd2.PerformerId &&
                contractGpd1.ShopId == contractGpd2.ShopId &&
                contractGpd1.ShopName == contractGpd2.ShopName &&
                contractGpd1.Confidant == contractGpd2.Confidant &&
                contractGpd1.CompanyId == contractGpd2.CompanyId &&
                contractGpd1.CompanyName == contractGpd2.CompanyName &&
                contractGpd1.CompanyAddress == contractGpd2.CompanyAddress &&
                contractGpd1.CompanyInnAndKpp == contractGpd2.CompanyInnAndKpp &&
                contractGpd1.CompanyAccountNumber == contractGpd2.CompanyAccountNumber &&
                contractGpd1.CompanyAccountBank == contractGpd2.CompanyAccountBank &&
                contractGpd1.CompanyCorrespondentAccountNumber == contractGpd2.CompanyCorrespondentAccountNumber &&
                contractGpd1.CompanyBik == contractGpd2.CompanyBik &&
                contractGpd1.CompanyOgrn == contractGpd2.CompanyOgrn &&
                contractGpd1.ContractGpdId == contractGpd2.ContractGpdId &&
                contractGpd1.ShopAddress == contractGpd2.ShopAddress &&
                contractGpd1.StartDate == contractGpd2.StartDate &&
                contractGpd1.EndDate == contractGpd2.EndDate &&
                contractGpd1.PaymentDate == contractGpd2.PaymentDate &&
                contractGpd1.Place == contractGpd2.Place &&
                contractGpd1.OriginalReceived == contractGpd2.OriginalReceived;
    }

    /// <summary>
    /// Вычисляет хэш-код для объекта <see cref="ContractGpdModel"/>.
    /// </summary>
    /// <param name="contractGpd">Объект для вычисления хэш-кода.</param>
    /// <returns>Хэш-код объекта.</returns>
    /// <exception cref="ArgumentNullException"/>
    public int GetHashCode(ContractGpdModel contractGpd)
    {
        ArgumentNullException.ThrowIfNull(contractGpd);

        var hashCode = new HashCode();
        hashCode.Add(contractGpd.Id);
        hashCode.Add(contractGpd.Number);
        hashCode.Add(contractGpd.SigningDate);
        hashCode.Add(contractGpd.HoldingDate);
        hashCode.Add(contractGpd.ProxyDate);
        hashCode.Add(contractGpd.PaymentSum);
        hashCode.Add(contractGpd.PerformerId);
        hashCode.Add(contractGpd.ShopId);
        hashCode.Add(contractGpd.ShopName);
        hashCode.Add(contractGpd.Confidant);
        hashCode.Add(contractGpd.CompanyId);
        hashCode.Add(contractGpd.CompanyName);
        hashCode.Add(contractGpd.CompanyAddress);
        hashCode.Add(contractGpd.CompanyInnAndKpp);
        hashCode.Add(contractGpd.CompanyAccountNumber);
        hashCode.Add(contractGpd.CompanyAccountBank);
        hashCode.Add(contractGpd.CompanyCorrespondentAccountNumber);
        hashCode.Add(contractGpd.CompanyBik);
        hashCode.Add(contractGpd.CompanyOgrn);
        hashCode.Add(contractGpd.ContractGpdId);
        hashCode.Add(contractGpd.ShopAddress);
        hashCode.Add(contractGpd.StartDate);
        hashCode.Add(contractGpd.EndDate);
        hashCode.Add(contractGpd.PaymentDate);
        hashCode.Add(contractGpd.Place);
        hashCode.Add(contractGpd.OriginalReceived);

        return hashCode.ToHashCode();
    }
}
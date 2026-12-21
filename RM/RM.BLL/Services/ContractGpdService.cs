using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infrastructure.Disposable;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Abstractions.Validators;
using RM.BLL.Mapping.MapperSets;
using RM.DAL.Abstractions.Repositories;

namespace RM.BLL.Services;

/// <summary>
/// Сервис договоров ГПД.
/// </summary>
public class ContractGpdService : DisposableBase, IContractGpdService
{
    private readonly IContractGpdRepository _contractGpdRepository;
    private readonly IPageOptionsValidator _pageOptionsValidator;
    private readonly IPageOptionsBllMappers _pageOptionsBllMappers;
    private readonly IContractGpdBllMappers _contractGpdBllMappers;

    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdService"/>.
    /// </summary>
    /// <param name="contractGpdRepository">Репозиторий договоров ГПД.</param>
    /// <param name="pageOptionsValidator">Валидатор настроек страницы.</param>
    /// <param name="pageOptionsBllMappers">Контейнер мапперов для работы с настройками страницы.</param>
    /// <param name="contractGpdBllMappers">Контейнер мапперов для работы с договорами ГПД.</param>
    public ContractGpdService(
        IContractGpdRepository contractGpdRepository,
        IPageOptionsValidator pageOptionsValidator,
        IPageOptionsBllMappers pageOptionsBllMappers,
        IContractGpdBllMappers contractGpdBllMappers)
    {
        ArgumentNullException.ThrowIfNull(contractGpdRepository, nameof(contractGpdRepository));
        ArgumentNullException.ThrowIfNull(pageOptionsValidator, nameof(pageOptionsValidator));
        ArgumentNullException.ThrowIfNull(pageOptionsBllMappers, nameof(pageOptionsBllMappers));
        ArgumentNullException.ThrowIfNull(contractGpdBllMappers, nameof(contractGpdBllMappers));

        _contractGpdRepository = contractGpdRepository;
        _pageOptionsValidator = pageOptionsValidator;
        _pageOptionsBllMappers = pageOptionsBllMappers;
        _contractGpdBllMappers = contractGpdBllMappers;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ContractGpdModel>> GetAllAsync(PageOptionsModel? pageOptions = null)
    {
        Infrastructure.Shared.Models.PageOptionsModel? pageOptionsLocal = null;

        if (pageOptions != null)
        {
            await _pageOptionsValidator.ValidateAndThrowAsync(pageOptions);

            pageOptionsLocal = _pageOptionsBllMappers.ToPageOptionsModel.Map(pageOptions);
        }

        var contractGpds = await _contractGpdRepository.GetAllAsync(pageOptionsLocal);

        var results = contractGpds.Select(_contractGpdBllMappers.ToContractGpdModel.Map)
                               .ToList();

        return results;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ContractGpdModel>> GetByPerformerIdAsync(
        Guid performerId,
        PageOptionsModel? pageOptions = null)
    {
        Infrastructure.Shared.Models.PageOptionsModel? pageOptionsLocal = null;

        if (pageOptions != null)
        {
            await _pageOptionsValidator.ValidateAndThrowAsync(pageOptions);

            pageOptionsLocal = _pageOptionsBllMappers.ToPageOptionsModel.Map(pageOptions);
        }

        var contractGpds = await _contractGpdRepository.GetByPerformerIdAsync(performerId, pageOptionsLocal);

        var results = contractGpds.Select(_contractGpdBllMappers.ToContractGpdModel.Map)
                               .ToList();

        return results;
    }

    /// <inheritdoc/>
    protected override void DisposeManagedResources()
    {
        _contractGpdRepository?.Dispose();
    }

    /// <inheritdoc/>
    protected override async ValueTask DisposeManagedResourcesAsync()
    {
        if (_contractGpdRepository != null)
        {
            await _contractGpdRepository.DisposeAsync().ConfigureAwait(false);
        }
    }
}
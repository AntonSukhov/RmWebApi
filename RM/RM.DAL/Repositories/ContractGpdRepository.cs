using Infrastructure.Disposable;
using Infrastructure.EntityFramework.Extensions;
using Infrastructure.Shared.Models;
using Microsoft.EntityFrameworkCore;
using RM.DAL.Abstractions.Entities;
using RM.DAL.Abstractions.Repositories;
using RM.DAL.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RM.DAL.Repositories;

/// <summary>
/// Реализация репозитория договоров ГПД.
/// </summary>
public class ContractGpdRepository : DisposableBase, IContractGpdRepository
{
    private readonly ContractGpdDbContextBase _dbContext;

    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdRepository"/>.
    /// </summary>
    /// <param name="dbContext">Контекст работы с БД договоров ГПД.</param>
    public ContractGpdRepository(ContractGpdDbContextBase dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext, nameof(dbContext));

        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ContractGpdEntity>> GetAllAsync(
        PageOptionsModel? pageOptions = null)
    {
        return await _dbContext.ContractGpds.AsNoTracking()
                                            .OrderBy(c => c.Id)
                                            .ToListAsync(pageOptions);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<ContractGpdEntity>> GetByPerformerIdAsync(
        Guid performerId,
        PageOptionsModel? pageOptions = null)
    {
        var entityId = await _dbContext.Performers
                                        .Where(p => p.Id == performerId)
                                        .Select(p => p.EntityId)
                                        .FirstOrDefaultAsync();

        if (entityId == default)
        {
            return [];
        }

        var performerIds = _dbContext.Performers
                                      .Where(p => p.EntityId == entityId)
                                      .Select(p => p.Id);

        return await _dbContext.ContractGpds.AsNoTracking()
                                            .Where(c => performerIds.Contains(c.PerformerId))
                                            .OrderBy(c => c.Id)
                                            .ToListAsync(pageOptions);
    }

    /// <inheritdoc/>
    protected override void DisposeManagedResources()
    {
        _dbContext?.Dispose();
    }

    /// <inheritdoc/>
    protected override async ValueTask DisposeManagedResourcesAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.DisposeAsync().ConfigureAwait(false);
        }
    }
}
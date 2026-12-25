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
namespace RM.DAL.Repositories
{
    /// <summary>
    /// Реализация репозитория исполнителей договоров.
    /// </summary>
    public class PerformerRepository : DisposableBase, IPerformerRepository
    {
        private readonly ContractGpdDbContextBase _dbContext;

        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformerRepository"/>.
        /// </summary>
        /// <param name="dbContext">Контекст работы с БД договоров ГПД.</param>
        public  PerformerRepository(ContractGpdDbContextBase dbContext)
        {
            ArgumentNullException.ThrowIfNull(dbContext, nameof(dbContext));

            _dbContext = dbContext;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<PerformerEntity>> GetAllAsync(
            PageOptionsModel? pageOptions = null)
        {
            return await _dbContext.Performers.AsNoTracking()
                                                .Where(p=> !p.EditDate.HasValue)
                                                .OrderBy(p => p.Id)
                                                .ToListAsync(pageOptions);
        }

        /// <inheritdoc/>
        public async Task<PerformerEntity?> GetByIdAsync(Guid performerId)
        {
            return await _dbContext.Performers.AsNoTracking()
                                              .SingleOrDefaultAsync(p => p.Id == performerId);
        }

        /// <inheritdoc/>
        public async Task CreateAsync(PerformerEntity performer)
        {
            await _dbContext.AddEntityAsync(performer);
        }

        /// <inheritdoc/>
        public async Task<Guid> UpdateAsync(PerformerEntity performer)
        {
            // Находим актуальную версию исполнителя по Id.
            // Обновление неактуальной версии (EditDate != null) запрещено.
            var currentVersion = await _dbContext.Performers
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == performer.Id && p.EditDate == null)
                ?? throw new InvalidOperationException(
                    $"Актуальная версия исполнителя по ИД '{performer.Id}' не найдена.");

            // Создаём новую версию с новым Id, тем же EntityId
            var newVersion = new PerformerEntity
            {
                Id = Guid.NewGuid(),
                EntityId = currentVersion.EntityId,
                CreateDate = DateTimeOffset.UtcNow,
                Creator = currentVersion.Creator, // Creator остаётся прежним
                EditDate = null,
                Editor = null,
                Snils = performer.Snils,
                Inn = performer.Inn,
                Surname = performer.Surname,
                Name = performer.Name,
                Patronymic = performer.Patronymic,
                Gender = performer.Gender,
                PassportNumber = performer.PassportNumber,
                PassportSeries = performer.PassportSeries,
                PassportIssuePlace = performer.PassportIssuePlace,
                PassportIssueDate = performer.PassportIssueDate,
                PassportDepartmentCode = performer.PassportDepartmentCode,
                PassportBirthPlace = performer.PassportBirthPlace,
                PassportBirthDate = performer.PassportBirthDate,
                PassportRegistrationPlace = performer.PassportRegistrationPlace
            };

            // Помечаем старую версию как устаревшую
            currentVersion.EditDate = DateTimeOffset.UtcNow;
            currentVersion.Editor = performer.Editor;

            // Переводим непринятые договоры (HoldingDate == null) на новую версию исполнителя:
            // принятые договоры (HoldingDate != null) остаются привязаны к старой версии.
            var notHeldContractGpds = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                .ToListAsync(_dbContext.ContractGpds
                    .Where(c => c.PerformerId == currentVersion.Id && c.HoldingDate == null));

            foreach (var contractGpd in notHeldContractGpds)
            {
                contractGpd.PerformerId = newVersion.Id;
            }

            // Добавляем новую версию и сохраняем все изменения в одной транзакции
            _dbContext.Performers.Add(newVersion);
            _dbContext.Entry(currentVersion).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return newVersion.Id;
        }

        /// <inheritdoc/>
        public async Task<int> DeleteAsync(Guid performerId, string editor)
        {
            return await _dbContext.Performers
                                    .Where(p => p.Id == performerId)
                                    .ExecuteUpdateAsync(s => s
                                        .SetProperty(p => p.EditDate, DateTimeOffset.UtcNow)
                                        .SetProperty(p => p.Editor, editor));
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
}
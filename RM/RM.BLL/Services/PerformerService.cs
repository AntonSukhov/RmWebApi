using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Infrastructure.Disposable;
using RM.BLL.Abstractions.Models;
using RM.BLL.Abstractions.Services;
using RM.BLL.Abstractions.Validators;
using RM.BLL.Exceptions;
using RM.BLL.Mapping.MapperSets;
using RM.DAL.Abstractions.Entities;
using RM.DAL.Abstractions.Repositories;

namespace RM.BLL.Services
{
    /// <summary>
    /// Реализация сервиса исполнителей договоров.
    /// </summary>
    public class PerformerService : DisposableBase, IPerformerService
    {
        private readonly IPerformerRepository _performerRepository;
        private readonly IPageOptionsValidator _pageOptionsValidator;
        private readonly IPerformerCreationModelValidator _performerCreationModelValidator;
        private readonly IPerformerUpdationModelValidator _performerUpdationModelValidator;
        private readonly IPageOptionsBllMappers _pageOptionsBllMappers;
        private readonly IPerformerBllMappers _performerBllMappers;

        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformerService"/>.
        /// </summary>
        /// <param name="performerRepository">Репозиторий исполнителей договоров.</param>
        /// <param name="pageOptionsValidator">Валидатор настроек страницы.</param>
        /// <param name="performerCreationModelValidator">Валидатор модели создания исполнителя договоров.</param>
        /// <param name="performerUpdationModelValidator">Валидатор модели обновления исполнителя договоров.</param>
        /// <param name="pageOptionsBllMappers">Контейнер мапперов для работы с настройками страницы.</param>
        /// <param name="performerBllMappers">Контейнер мапперов для работы с исполнителями договоров.</param>
        public PerformerService(IPerformerRepository performerRepository, 
            IPageOptionsValidator pageOptionsValidator,
            IPerformerCreationModelValidator performerCreationModelValidator,
            IPerformerUpdationModelValidator performerUpdationModelValidator,
            IPageOptionsBllMappers pageOptionsBllMappers,
            IPerformerBllMappers performerBllMappers)
        {
            ArgumentNullException.ThrowIfNull(performerRepository, nameof(performerRepository));
            ArgumentNullException.ThrowIfNull(pageOptionsValidator, nameof(pageOptionsValidator));
            ArgumentNullException.ThrowIfNull(performerCreationModelValidator, nameof(performerCreationModelValidator));
            ArgumentNullException.ThrowIfNull(performerUpdationModelValidator, nameof(performerUpdationModelValidator));
            ArgumentNullException.ThrowIfNull(pageOptionsBllMappers, nameof(pageOptionsBllMappers));
            ArgumentNullException.ThrowIfNull(performerBllMappers, nameof(performerBllMappers));

            _performerRepository = performerRepository;
            _pageOptionsValidator = pageOptionsValidator;
            _performerCreationModelValidator = performerCreationModelValidator;
            _performerUpdationModelValidator = performerUpdationModelValidator;
            _pageOptionsBllMappers = pageOptionsBllMappers;
            _performerBllMappers = performerBllMappers;
        }


        /// <inheritdoc/>
        public async Task<IReadOnlyCollection<PerformerModel>> GetAllAsync(
            PageOptionsModel? pageOptions = null)
        {
            Infrastructure.Shared.Models.PageOptionsModel? pageOptionsLocal = null;

            if (pageOptions != null)
            {
                await _pageOptionsValidator.ValidateAndThrowAsync(pageOptions);

                pageOptionsLocal = _pageOptionsBllMappers.ToPageOptionsModel.Map(pageOptions);
            }
            
            var performers = await _performerRepository.GetAllAsync(pageOptionsLocal);

            var results = performers.Select(_performerBllMappers.ToPerformerModel.Map)
                                    .ToList();

            return results;
        }

        /// <inheritdoc/>
        public async Task<PerformerModel?> GetByIdAsync(Guid performerId)
        {
            var performerEntity = await _performerRepository.GetByIdAsync(performerId);

            var result = performerEntity is not null? 
                _performerBllMappers.ToPerformerModel.Map(performerEntity) : null;

            return result;
        }

        /// <inheritdoc/>
        public async Task<Guid> CreateAsync(PerformerCreationModel performerCreationModel)
        {
            ArgumentNullException.ThrowIfNull(performerCreationModel);

            await _performerCreationModelValidator.ValidateAndThrowAsync(performerCreationModel);

            var performer = _performerBllMappers.ToPerformerEntity.Map(performerCreationModel);

            performer.Id = Guid.NewGuid();
            performer.EntityId = performer.Id;
            performer.CreateDate = DateTimeOffset.UtcNow;

            await _performerRepository.CreateAsync(performer);

            return performer.Id;
        }

        /// <inheritdoc/>
        public async Task<Guid> UpdateAsync(PerformerUpdationModel performerUpdationModel)
        {
            ArgumentNullException.ThrowIfNull(performerUpdationModel);

            await _performerUpdationModelValidator.ValidateAndThrowAsync(performerUpdationModel);

            var existingPerformer = await _performerRepository.GetByIdAsync(performerUpdationModel.Id) 
                ?? throw new DataNotFoundException(
                        $"Исполнитель договоров по ИД '{performerUpdationModel.Id}' не существует.");

            if (existingPerformer.EditDate != null)
            {
                throw new ConflictException(
                    $"Исполнитель договоров по ИД '{performerUpdationModel.Id}' был изменён и больше не является актуальным.");
            }

            if (!HasChanges(performerUpdationModel, existingPerformer))
            {
                throw new BusinessRuleException(
                    $"Данные исполнителя договоров по ИД '{performerUpdationModel.Id}' не изменились.");
            }

            var performer = _performerBllMappers.ToPerformerEntityForUpdate.Map(performerUpdationModel);

            performer.EditDate = DateTimeOffset.UtcNow;

            return await _performerRepository.UpdateAsync(performer);
        }

        /// <inheritdoc/>
        public async Task DeleteAsync(Guid performerId, string editor)
        {
            var deletedCount = await _performerRepository.DeleteAsync(performerId, editor);

            if (deletedCount == 0)
            {
                throw new DataNotFoundException($"Исполнитель договоров по ИД '{performerId}' не существует.");
            }
        }

        /// <summary>
        /// Проверяет, изменились ли данные исполнителя договоров относительно сохранённой версии.
        /// </summary>
        /// <param name="model">Модель обновления исполнителя договоров.</param>
        /// <param name="existingPerformer">Сохранённая версия исполнителя договоров.</param>
        /// <returns><see langword="true"/>, если хотя бы одно поле отличается.</returns>
        private static bool HasChanges(PerformerUpdationModel model, PerformerEntity existingPerformer) =>
            !AreEqual(model.Snils, existingPerformer.Snils) ||
            !AreEqual(model.Inn, existingPerformer.Inn) ||
            !AreEqual(model.Surname, existingPerformer.Surname) ||
            !AreEqual(model.Name, existingPerformer.Name) ||
            !AreEqual(model.Patronymic, existingPerformer.Patronymic) ||
            (int)model.Gender != existingPerformer.Gender ||
            !AreEqual(model.PassportNumber, existingPerformer.PassportNumber) ||
            !AreEqual(model.PassportSeries, existingPerformer.PassportSeries) ||
            !AreEqual(model.PassportIssuePlace, existingPerformer.PassportIssuePlace) ||
            !AreEqual(model.PassportDepartmentCode, existingPerformer.PassportDepartmentCode) ||
            model.PassportIssueDate != existingPerformer.PassportIssueDate ||
            !AreEqual(model.PassportBirthPlace, existingPerformer.PassportBirthPlace) ||
            model.PassportBirthDate != existingPerformer.PassportBirthDate ||
            !AreEqual(model.PassportRegistrationPlace, existingPerformer.PassportRegistrationPlace);

        /// <summary>
        /// Сравнивает строковые значения, считая <see langword="null"/> и пустую строку эквивалентными.
        /// </summary>
        /// <param name="left">Первое значение.</param>
        /// <param name="right">Второе значение.</param>
        /// <returns><see langword="true"/>, если значения эквивалентны.</returns>
        private static bool AreEqual(string? left, string? right) =>
            string.Equals(
                string.IsNullOrWhiteSpace(left) ? null : left,
                string.IsNullOrWhiteSpace(right) ? null : right,
                StringComparison.Ordinal);

        /// <inheritdoc/>
        protected override void DisposeManagedResources()
        {
            _performerRepository?.Dispose();
        }

        /// <inheritdoc/>
        protected override async ValueTask DisposeManagedResourcesAsync()
        {
            if(_performerRepository != null)
            {
                await _performerRepository.DisposeAsync().ConfigureAwait(false);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RM.Api.DTOs.Requests;
using RM.Api.DTOs.Responses;
using RM.BLL.Abstractions.Services;
using RM.WebApi.Mapping.MapperSets;
using Swashbuckle.AspNetCore.Annotations;

namespace RM.WebApi.Controllers;

/// <summary>
/// Контроллер работы с исполнителями договоров.
/// </summary>
[ApiController]
[Route("api/performer")]
[Tags("Performers")]
public class PerformerController : ControllerBase
{
    private readonly IPerformerService _performerService;
    private readonly IPerformerApiMappers _performerApiMappers;
    private readonly IPageOptionsApiMappers _pageOptionsApiMappers;

    /// <summary>
    /// Инициализирует экземпляр <see cref="PerformerController"/>.
    /// </summary>
    /// <param name="performerService">Сервис работы с исполнителями договоров.</param>
    /// <param name="performerApiMappers">Контейнер мапперов для работы с исполнителями договоров.</param>
    /// <param name="pageOptionsApiMappers">Контейнер мапперов для работы с настройками страницы.</param>
    public PerformerController(
        IPerformerService performerService,
        IPerformerApiMappers performerApiMappers,
        IPageOptionsApiMappers pageOptionsApiMappers)
    {
        ArgumentNullException.ThrowIfNull(performerService, nameof(performerService));
        ArgumentNullException.ThrowIfNull(performerApiMappers, nameof(performerApiMappers));
        ArgumentNullException.ThrowIfNull(pageOptionsApiMappers, nameof(pageOptionsApiMappers));

        _performerService = performerService;
        _performerApiMappers = performerApiMappers;
        _pageOptionsApiMappers = pageOptionsApiMappers;
    }

    /// <summary>
    /// Предоставляет всех испольнителей договоров.
    /// </summary>
    /// <param name="pageOptions">Настройки страницы.</param>
    /// <returns>Испольнители договоров.</returns>
    [HttpGet("all")]
    [SwaggerOperation(OperationId = "GetPerformersAsync")]
    public async Task<IReadOnlyList<PerformerResponse>> GetAllAsync(
        [FromQuery] PageOptionsRequest pageOptions)
    {
        var pageOptionsModel = _pageOptionsApiMappers.ToPageOptionsModel.Map(pageOptions);

        var performers = await _performerService.GetAllAsync(pageOptionsModel);

        var result = performers?.Select(_performerApiMappers.ToPerformerResponse.Map).ToList() ?? [];

        return result;
    }

    /// <summary>
    /// Предоставляет исполнителя договоров по его ИД.
    /// </summary>
    /// <param name="performerId">ИД исполнителя договоров.</param>
    /// <returns>Вид работ.</returns>
    [HttpGet("{performerId:guid}")]
    [SwaggerOperation(OperationId = "GetPerformerAsync")]
    public async Task<PerformerResponse?> GetByIdAsync(Guid performerId)
    {
        var workType = await _performerService.GetByIdAsync(performerId);

        var result = workType is not null? _performerApiMappers.ToPerformerResponse.Map(workType): null;

        return result;
    }

    /// <summary>
    /// Создаёт исполнителя договоров.
    /// </summary>
    /// <param name="performerCreationRequest">Запрос на создание исполнителя договоров.</param>
    /// <returns>ИД созданного исполнителя договоров.</returns>
    [HttpPost]
    [SwaggerOperation(OperationId = "CreatePerformerAsync")]
    public async Task<Guid> CreateAsync(PerformerCreationRequest performerCreationRequest)
    {
        var performerCreationModel = _performerApiMappers.ToPerformerCreationModel.Map(performerCreationRequest);

        var result = await _performerService.CreateAsync(performerCreationModel);

        return result;
    }

    /// <summary>
    /// Обновляет исполнителя договоров.
    /// </summary>
    /// <param name="performerUpdationRequest">Запрос на обновление исполнителя договоров.</param>
    /// <returns>ИД новой версии исполнителя договоров.</returns>
    [HttpPut]
    [SwaggerOperation(OperationId = "UpdatePerformerAsync")]
    public async Task<Guid> UpdateAsync(PerformerUpdationRequest performerUpdationRequest)
    {
        var performerUpdationModel = _performerApiMappers.ToPerformerUpdationModel.Map(performerUpdationRequest);

        var result = await _performerService.UpdateAsync(performerUpdationModel);

        return result;
    }

    /// <summary>
    /// Логически удаляет исполнителя договоров.
    /// </summary>
    /// <param name="performerId">ИД удаляемого исполнителя договоров.</param>
    /// <param name="editor">Пользователь, выполнивший удаление.</param>
    /// <returns/>
    [HttpDelete("{performerId:guid}")]
    [SwaggerOperation(OperationId = "DeletePerformerAsync")]
    public async Task DeleteAsync(Guid performerId, [FromQuery] string editor)
    {
        await _performerService.DeleteAsync(performerId, editor);
    }
}

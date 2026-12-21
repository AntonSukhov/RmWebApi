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
/// Контроллер работы с договорами ГПД.
/// </summary>
[ApiController]
[Route("api/contract-gpd")]
[Tags("ContractGpds")]
public class ContractGpdController : ControllerBase
{
    private readonly IContractGpdService _contractGpdService;
    private readonly IContractGpdApiMappers _contractGpdApiMappers;
    private readonly IPageOptionsApiMappers _pageOptionsApiMappers;

    /// <summary>
    /// Инициализирует экземпляр <see cref="ContractGpdController"/>.
    /// </summary>
    /// <param name="contractGpdService">Сервис работы с договорами ГПД.</param>
    /// <param name="contractGpdApiMappers">Контейнер мапперов для работы с договорами ГПД.</param>
    /// <param name="pageOptionsApiMappers">Контейнер мапперов для работы с настройками страницы.</param>
    public ContractGpdController(
        IContractGpdService contractGpdService,
        IContractGpdApiMappers contractGpdApiMappers,
        IPageOptionsApiMappers pageOptionsApiMappers)
    {
        ArgumentNullException.ThrowIfNull(contractGpdService, nameof(contractGpdService));
        ArgumentNullException.ThrowIfNull(contractGpdApiMappers, nameof(contractGpdApiMappers));
        ArgumentNullException.ThrowIfNull(pageOptionsApiMappers, nameof(pageOptionsApiMappers));

        _contractGpdService = contractGpdService;
        _contractGpdApiMappers = contractGpdApiMappers;
        _pageOptionsApiMappers = pageOptionsApiMappers;
    }

    /// <summary>
    /// Предоставляет все договоры ГПД.
    /// </summary>
    /// <param name="pageOptions">Настройки страницы.</param>
    /// <returns>Договоры ГПД.</returns>
    [HttpGet("all")]
    [SwaggerOperation(OperationId = "GetContractGpdsAsync")]
    public async Task<IReadOnlyList<ContractGpdResponse>> GetAllAsync(
        [FromQuery] PageOptionsRequest pageOptions)
    {
        var pageOptionsModel = _pageOptionsApiMappers.ToPageOptionsModel.Map(pageOptions);

        var contractGpds = await _contractGpdService.GetAllAsync(pageOptionsModel);

        var result = contractGpds?.Select(_contractGpdApiMappers.ToContractGpdResponse.Map).ToList() ?? [];

        return result;
    }

    /// <summary>
    /// Предоставляет договоры ГПД указанного исполнителя договоров.
    /// </summary>
    /// <param name="performerId">ИД исполнителя договоров.</param>
    /// <param name="pageOptions">Настройки страницы.</param>
    /// <returns>Договоры ГПД исполнителя договоров.</returns>
    [HttpGet("performer/{performerId:guid}")]
    [SwaggerOperation(OperationId = "GetContractGpdsByPerformerAsync")]
    public async Task<IReadOnlyList<ContractGpdResponse>> GetByPerformerIdAsync(
        Guid performerId,
        [FromQuery] PageOptionsRequest pageOptions)
    {
        var pageOptionsModel = _pageOptionsApiMappers.ToPageOptionsModel.Map(pageOptions);

        var contractGpds = await _contractGpdService.GetByPerformerIdAsync(performerId, pageOptionsModel);

        var result = contractGpds?.Select(_contractGpdApiMappers.ToContractGpdResponse.Map).ToList() ?? [];

        return result;
    }
}
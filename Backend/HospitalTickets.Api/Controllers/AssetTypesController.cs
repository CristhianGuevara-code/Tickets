
using HospitalTickets.Api.Constants;
using HospitalTickets.Api.DTOs.AssetTypes;
using HospitalTickets.Api.Services.AssetTypes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalTickets.Api.Controllers;

[ApiController]
[Route("api/asset-types")]
[Authorize(Roles = RoleNames.Admin)]
public class AssetTypesController : ControllerBase
{
    private readonly AssetTypeService _assetTypeService;

    public AssetTypesController(AssetTypeService assetTypeService)
    {
        _assetTypeService = assetTypeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AssetTypeResponseDto>>> GetAll()
    {
        var assetTypes = await _assetTypeService.GetAllAsync();

        return Ok(assetTypes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AssetTypeResponseDto>> GetById(Guid id)
    {
        var assetType = await _assetTypeService.GetByIdAsync(id);

        if (assetType is null)
        {
            return NotFound(new
            {
                message = "No se encontró el tipo de activo solicitado."
            });
        }

        return Ok(assetType);
    }

    [HttpPost]
    public async Task<ActionResult<AssetTypeResponseDto>> Create(
        [FromBody] CreateAssetTypeDto dto)
    {
        try
        {
            var assetType = await _assetTypeService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = assetType.Id },
                assetType
            );
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AssetTypeResponseDto>> Update(
        Guid id,
        [FromBody] UpdateAssetTypeDto dto)
    {
        try
        {
            var assetType = await _assetTypeService.UpdateAsync(id, dto);

            if (assetType is null)
            {
                return NotFound(new
                {
                    message = "No se encontró el tipo de activo solicitado."
                });
            }

            return Ok(assetType);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> SetActive(
        Guid id,
        [FromQuery] bool isActive)
    {
        var result = await _assetTypeService.SetActiveAsync(id, isActive);

        if (!result)
        {
            return NotFound(new
            {
                message = "No se encontró el tipo de activo solicitado."
            });
        }

        return Ok(new
        {
            message = isActive
                ? "Tipo de activo activado correctamente."
                : "Tipo de activo desactivado correctamente."
        });
    }
}

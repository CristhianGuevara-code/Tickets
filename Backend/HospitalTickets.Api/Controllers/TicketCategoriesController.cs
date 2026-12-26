
using HospitalTickets.Api.Constants;
using HospitalTickets.Api.DTOs.TicketCategories;
using HospitalTickets.Api.Services.TicketCategories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalTickets.Api.Controllers;

[ApiController]
[Route("api/ticket-categories")]
[Authorize(Roles = RoleNames.Admin)]
public class TicketCategoriesController : ControllerBase
{
    private readonly TicketCategoryService _categoryService;

    public TicketCategoriesController(TicketCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<List<TicketCategoryResponseDto>>> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();

        return Ok(categories);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TicketCategoryResponseDto>> GetById(Guid id)
    {
        var category = await _categoryService.GetByIdAsync(id);

        if (category is null)
        {
            return NotFound(new
            {
                message = "No se encontró la categoría solicitada."
            });
        }

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<TicketCategoryResponseDto>> Create(
        [FromBody] CreateTicketCategoryDto dto)
    {
        try
        {
            var category = await _categoryService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                category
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
    public async Task<ActionResult<TicketCategoryResponseDto>> Update(
        Guid id,
        [FromBody] UpdateTicketCategoryDto dto)
    {
        try
        {
            var category = await _categoryService.UpdateAsync(id, dto);

            if (category is null)
            {
                return NotFound(new
                {
                    message = "No se encontró la categoría solicitada."
                });
            }

            return Ok(category);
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
        var result = await _categoryService.SetActiveAsync(id, isActive);

        if (!result)
        {
            return NotFound(new
            {
                message = "No se encontró la categoría solicitada."
            });
        }

        return Ok(new
        {
            message = isActive
                ? "Categoría activada correctamente."
                : "Categoría desactivada correctamente."
        });
    }
}

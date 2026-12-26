
using HospitalTickets.Api.Constants;
using HospitalTickets.Api.DTOs.Departments;
using HospitalTickets.Api.Services.Departments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalTickets.Api.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize(Roles = RoleNames.Admin)]
public class DepartmentsController : ControllerBase
{
    private readonly DepartmentService _departmentService;

    public DepartmentsController(DepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DepartmentResponseDto>>> GetAll()
    {
        var departments = await _departmentService.GetAllAsync();

        return Ok(departments);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DepartmentResponseDto>> GetById(Guid id)
    {
        var department = await _departmentService.GetByIdAsync(id);

        if (department is null)
        {
            return NotFound(new
            {
                message = "No se encontró el departamento solicitado."
            });
        }

        return Ok(department);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentResponseDto>> Create(
        [FromBody] CreateDepartmentDto dto)
    {
        try
        {
            var department = await _departmentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = department.Id },
                department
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
    public async Task<ActionResult<DepartmentResponseDto>> Update(
        Guid id,
        [FromBody] UpdateDepartmentDto dto)
    {
        try
        {
            var department = await _departmentService.UpdateAsync(id, dto);

            if (department is null)
            {
                return NotFound(new
                {
                    message = "No se encontró el departamento solicitado."
                });
            }

            return Ok(department);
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
    public async Task<ActionResult> SetActive(
        Guid id,
        [FromQuery] bool isActive)
    {
        var result = await _departmentService.SetActiveAsync(id, isActive);

        if (!result)
        {
            return NotFound(new
            {
                message = "No se encontró el departamento solicitado."
            });
        }

        return Ok(new
        {
            message = isActive
                ? "Departamento activado correctamente."
                : "Departamento desactivado correctamente."
        });
    }
}

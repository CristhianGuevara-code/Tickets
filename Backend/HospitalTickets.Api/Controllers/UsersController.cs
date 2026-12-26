using HospitalTickets.Api.Constants;
using HospitalTickets.Api.DTOs.Users;
using HospitalTickets.Api.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalTickets.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }


    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult<List<UserResponseDto>>> GetAll()
    {
        var users = await _userService.GetAllAsync();

        return Ok(users);
    }


[HttpGet("{id:guid}")]
[Authorize(Roles = RoleNames.Admin)]
public async Task<ActionResult<UserResponseDto>> GetById(Guid id)
{
    var user = await _userService.GetByIdAsync(id);

    if (user is null)
        return NotFound(new
        {
            message = "No se encontró el usuario solicitado."
        });

    return Ok(user);
}


[HttpPost]
[Authorize(Roles = RoleNames.Admin)]
public async Task<ActionResult<UserResponseDto>> Create(
    [FromBody] CreateUserDto dto)
{
    try
    {
        var user = await _userService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            user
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
[Authorize(Roles = RoleNames.Admin)]
public async Task<ActionResult<UserResponseDto>> Update(
    Guid id,
    [FromBody] UpdateUserDto dto)
{
    var currentUserIdValue = User.FindFirstValue(
        ClaimTypes.NameIdentifier
    );

    if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        return Unauthorized();

    try
    {
        var user = await _userService.UpdateAsync(
            id,
            dto,
            currentUserId
        );

        if (user is null)
            return NotFound(new
            {
                message = "No se encontró el usuario solicitado."
            });

        return Ok(user);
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
[Authorize(Roles = RoleNames.Admin)]
public async Task<ActionResult<UserResponseDto>> SetActive(
    Guid id,
    [FromQuery] bool isActive)
{
    var currentUserIdValue = User.FindFirstValue(
        ClaimTypes.NameIdentifier
    );

    if (!Guid.TryParse(currentUserIdValue, out var currentUserId))
        return Unauthorized();

    try
    {
        var user = await _userService.SetActiveAsync(
            id,
            isActive,
            currentUserId
        );

        if (user is null)
            return NotFound(new
            {
                message = "No se encontró el usuario solicitado."
            });

        return Ok(user);
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new
        {
            message = ex.Message
        });
    }
}


[HttpPut("{id:guid}/reset-password")]
[Authorize(Roles = RoleNames.Admin)]
public async Task<IActionResult> ResetPassword(
    Guid id,
    [FromBody] ResetPasswordDto dto)
{
    var result = await _userService.ResetPasswordAsync(id, dto);

    if (!result)
        return NotFound(new
        {
            message = "No se encontró el usuario solicitado."
        });

    return Ok(new
    {
        message = "La contraseña fue restablecida correctamente. El usuario deberá cambiarla al iniciar sesión."
    });
}

[HttpPut("change-password")]
public async Task<IActionResult> ChangePassword(
    [FromBody] ChangePasswordDto dto)
{
    var userIdValue = User.FindFirstValue(
        ClaimTypes.NameIdentifier
    );

    if (!Guid.TryParse(userIdValue, out var userId))
        return Unauthorized();

    try
    {
        var result = await _userService.ChangePasswordAsync(
            userId,
            dto
        );

        if (!result)
            return Unauthorized(new
            {
                message = "El usuario no existe o está inactivo."
            });

        return Ok(new
        {
            message = "Contraseña actualizada correctamente. Iniciá sesión nuevamente."
        });
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new
        {
            message = ex.Message
        });
    }
}

}
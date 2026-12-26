using HospitalTickets.Api.Data;
using HospitalTickets.Api.Entities;
using HospitalTickets.Api.DTOs.Users;
using HospitalTickets.Api.Services;
using Microsoft.EntityFrameworkCore;
using HospitalTickets.Api.Constants;

namespace HospitalTickets.Api.Services.Users;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;

    public UserService(
        AppDbContext context,
        PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<List<UserResponseDto>> GetAllAsync()
{
    return await _context.Users
        .AsNoTracking()
        .Include(u => u.Role)
        .OrderBy(u => u.FullName)
        .Select(u => new UserResponseDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            RoleId = u.RoleId,
            RoleName = u.Role.Name,
            IsActive = u.IsActive,
            MustChangePassword = u.MustChangePassword,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        })
        .ToListAsync();
}

public async Task<UserResponseDto?> GetByIdAsync(Guid id)
{
    return await _context.Users
        .AsNoTracking()
        .Where(u => u.Id == id)
        .Select(u => new UserResponseDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            RoleId = u.RoleId,
            RoleName = u.Role.Name,
            IsActive = u.IsActive,
            MustChangePassword = u.MustChangePassword,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        })
        .FirstOrDefaultAsync();
}

public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
{
    var fullName = dto.FullName.Trim();
    var email = dto.Email.Trim().ToLowerInvariant();

    // Verify that the email is not already registered.
    var emailExists = await _context.Users
        .AnyAsync(u => u.Email.ToLower() == email);

    if (emailExists)
        throw new InvalidOperationException(
            "Ya existe un usuario registrado con ese correo electrónico.");

    // Verify that the selected role exists and is active.
    var role = await _context.Roles
        .FirstOrDefaultAsync(r =>
            r.Id == dto.RoleId &&
            r.IsActive);

    if (role is null)
        throw new InvalidOperationException(
            "El rol seleccionado no existe o está inactivo.");

    // Only the initially supported roles are allowed.
    if (role.Name != RoleNames.Admin &&
        role.Name != RoleNames.Technician)
    {
        throw new InvalidOperationException(
            "El rol seleccionado no está permitido.");
    }

    var user = new UserEntity
    {
        FullName = fullName,
        Email = email,
        RoleId = role.Id,
        IsActive = true,
        MustChangePassword = true
    };

    // Hash the temporary password.
    user.PasswordHash = _passwordService.HashPassword(
        user,
        dto.TemporaryPassword
    );

    _context.Users.Add(user);

    await _context.SaveChangesAsync();

    return new UserResponseDto
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        RoleId = user.RoleId,
        RoleName = role.Name,
        IsActive = user.IsActive,
        MustChangePassword = user.MustChangePassword,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}

public async Task<UserResponseDto?> UpdateAsync(
    Guid id,
    UpdateUserDto dto,
    Guid currentUserId)
{
    var user = await _context.Users
        .Include(u => u.Role)
        .FirstOrDefaultAsync(u => u.Id == id);

    if (user is null)
        return null;

    var fullName = dto.FullName.Trim();
    var email = dto.Email.Trim().ToLowerInvariant();

    var emailExists = await _context.Users
        .AnyAsync(u => u.Id != id && u.Email.ToLower() == email);

    if (emailExists)
        throw new InvalidOperationException(
            "Ya existe otro usuario registrado con ese correo electrónico.");

    var newRole = await _context.Roles
        .FirstOrDefaultAsync(r => r.Id == dto.RoleId && r.IsActive);

    if (newRole is null ||
        (newRole.Name != RoleNames.Admin &&
         newRole.Name != RoleNames.Technician))
    {
        throw new InvalidOperationException(
            "El rol seleccionado no existe, está inactivo o no está permitido.");
    }

    if (user.Id == currentUserId && user.RoleId != newRole.Id)
        throw new InvalidOperationException(
            "No podés modificar tu propio rol.");

    if (user.IsActive &&
        user.Role.Name == RoleNames.Admin &&
        newRole.Name != RoleNames.Admin)
    {
        var activeAdmins = await _context.Users
            .CountAsync(u =>
                u.IsActive &&
                u.Role.Name == RoleNames.Admin);

        if (activeAdmins <= 1)
            throw new InvalidOperationException(
                "No podés quitar el rol al último administrador activo.");
    }

    user.FullName = fullName;
    user.Email = email;
    user.RoleId = newRole.Id;
    user.Role = newRole;
    user.UpdatedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();

    return new UserResponseDto
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        RoleId = user.RoleId,
        RoleName = newRole.Name,
        IsActive = user.IsActive,
        MustChangePassword = user.MustChangePassword,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}

public async Task<UserResponseDto?> SetActiveAsync(
    Guid id,
    bool isActive,
    Guid currentUserId)
{
    var user = await _context.Users
        .Include(u => u.Role)
        .FirstOrDefaultAsync(u => u.Id == id);

    if (user is null)
        return null;

    // Prevent an administrator from deactivating their own account.
    if (!isActive && user.Id == currentUserId)
        throw new InvalidOperationException(
            "No podés desactivar tu propia cuenta.");

    // Prevent deactivating the last active administrator.
    if (!isActive &&
        user.IsActive &&
        user.Role.Name == RoleNames.Admin)
    {
        var activeAdmins = await _context.Users
            .CountAsync(u =>
                u.IsActive &&
                u.Role.Name == RoleNames.Admin);

        if (activeAdmins <= 1)
            throw new InvalidOperationException(
                "No podés desactivar al último administrador activo.");
    }

    if (user.IsActive != isActive)
    {
        user.IsActive = isActive;
        user.TokenVersion++;
    }
    
    user.UpdatedAt = DateTime.UtcNow;

    // Revoke all active refresh tokens when deactivating an account.
    if (!isActive)
    {
        var now = DateTime.UtcNow;

        var activeTokens = await _context.RefreshTokens
            .Where(rt =>
                rt.UserId == user.Id &&
                rt.RevokedAt == null)
            .ToListAsync();

        foreach (var token in activeTokens)
        {
            token.RevokedAt = now;
        }
    }

    await _context.SaveChangesAsync();

    return new UserResponseDto
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        RoleId = user.RoleId,
        RoleName = user.Role.Name,
        IsActive = user.IsActive,
        MustChangePassword = user.MustChangePassword,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}

public async Task<bool> ResetPasswordAsync(
    Guid id,
    ResetPasswordDto dto)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Id == id);

    if (user is null)
        return false;

    user.PasswordHash = _passwordService.HashPassword(
        user,
        dto.TemporaryPassword
    );

    user.MustChangePassword = true;
    user.TokenVersion++;
    user.UpdatedAt = DateTime.UtcNow;

    // Revoke all active refresh tokens.
    var now = DateTime.UtcNow;

    var activeTokens = await _context.RefreshTokens
        .Where(rt =>
            rt.UserId == user.Id &&
            rt.RevokedAt == null)
        .ToListAsync();

    foreach (var token in activeTokens)
    {
        token.RevokedAt = now;
    }

    await _context.SaveChangesAsync();

    return true;
}

public async Task<bool> ChangePasswordAsync(
    Guid userId,
    ChangePasswordDto dto)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);

    if (user is null)
        return false;

    var currentPasswordIsValid = _passwordService.VerifyPassword(
        user,
        user.PasswordHash,
        dto.CurrentPassword
    );

    if (!currentPasswordIsValid)
        throw new InvalidOperationException(
            "La contraseña actual es incorrecta.");

    if (dto.CurrentPassword == dto.NewPassword)
        throw new InvalidOperationException(
            "La nueva contraseña debe ser diferente a la actual.");

    user.PasswordHash = _passwordService.HashPassword(
        user,
        dto.NewPassword
    );

    user.MustChangePassword = false;
    user.TokenVersion++;
    user.UpdatedAt = DateTime.UtcNow;

    // Revoke all active refresh tokens.
    var now = DateTime.UtcNow;

    var activeTokens = await _context.RefreshTokens
        .Where(rt =>
            rt.UserId == user.Id &&
            rt.RevokedAt == null)
        .ToListAsync();

    foreach (var token in activeTokens)
    {
        token.RevokedAt = now;
    }

    await _context.SaveChangesAsync();

    return true;
}
}
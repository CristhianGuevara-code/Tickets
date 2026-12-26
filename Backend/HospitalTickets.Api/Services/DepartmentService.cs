
using HospitalTickets.Api.Data;
using HospitalTickets.Api.DTOs.Departments;
using HospitalTickets.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalTickets.Api.Services.Departments;

public class DepartmentService
{
    private readonly AppDbContext _context;

    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => MapToResponse(d))
            .ToListAsync();
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(Guid id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);

        return department is null ? null : MapToResponse(department);
    }

    public async Task<DepartmentResponseDto> CreateAsync(
        CreateDepartmentDto dto)
    {
        var name = NormalizeName(dto.Name);

        await EnsureNameIsAvailableAsync(name);

        var department = new DepartmentEntity
        {
            Name = name,
            Description = NormalizeOptionalText(dto.Description),
            Location = NormalizeOptionalText(dto.Location)
        };

        _context.Departments.Add(department);

        await _context.SaveChangesAsync();

        return MapToResponse(department);
    }

    public async Task<DepartmentResponseDto?> UpdateAsync(
        Guid id,
        UpdateDepartmentDto dto)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department is null)
            return null;

        var name = NormalizeName(dto.Name);

        await EnsureNameIsAvailableAsync(name, id);

        department.Name = name;
        department.Description = NormalizeOptionalText(dto.Description);
        department.Location = NormalizeOptionalText(dto.Location);
        department.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(department);
    }

    public async Task<bool> SetActiveAsync(Guid id, bool isActive)
    {
        var department = await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department is null)
            return false;

        if (department.IsActive == isActive)
            return true;

        department.IsActive = isActive;
        department.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task EnsureNameIsAvailableAsync(
        string name,
        Guid? excludeId = null)
    {
        var exists = await _context.Departments
            .AnyAsync(d =>
                d.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || d.Id != excludeId.Value));

        if (exists)
        {
            throw new InvalidOperationException(
                "Ya existe un departamento con ese nombre.");
        }
    }

    private static string NormalizeName(string name)
    {
        return name.Trim();
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static DepartmentResponseDto MapToResponse(
        DepartmentEntity department)
    {
        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            Location = department.Location,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }
}


using HospitalTickets.Api.Data;
using HospitalTickets.Api.DTOs.TicketCategories;
using HospitalTickets.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalTickets.Api.Services.TicketCategories;

public class TicketCategoryService
{
    private readonly AppDbContext _context;

    public TicketCategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketCategoryResponseDto>> GetAllAsync()
    {
        return await _context.TicketCategories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => MapToResponse(c))
            .ToListAsync();
    }

    public async Task<TicketCategoryResponseDto?> GetByIdAsync(Guid id)
    {
        var category = await _context.TicketCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return category is null ? null : MapToResponse(category);
    }

   
public async Task<TicketCategoryResponseDto> CreateAsync(
    CreateTicketCategoryDto dto)
{
    var name = NormalizeName(dto.Name);

    await EnsureNameIsAvailableAsync(name);

    var nextDisplayOrder = await _context.TicketCategories
        .Select(c => (int?)c.DisplayOrder)
        .MaxAsync() ?? 0;

    var category = new TicketCategoryEntity
    {
        Name = name,
        Description = NormalizeOptionalText(dto.Description),
        DisplayOrder = nextDisplayOrder + 1
    };

    _context.TicketCategories.Add(category);

    await _context.SaveChangesAsync();

    return MapToResponse(category);
}


    public async Task<TicketCategoryResponseDto?> UpdateAsync(
        Guid id,
        UpdateTicketCategoryDto dto)
    {
        var category = await _context.TicketCategories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return null;

        var name = NormalizeName(dto.Name);

        await EnsureNameIsAvailableAsync(name, id);

        category.Name = name;
        category.Description = NormalizeOptionalText(dto.Description);
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(category);
    }

    public async Task<bool> SetActiveAsync(Guid id, bool isActive)
    {
        var category = await _context.TicketCategories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return false;

        if (category.IsActive == isActive)
            return true;

        category.IsActive = isActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task EnsureNameIsAvailableAsync(
        string name,
        Guid? excludeId = null)
    {
        var exists = await _context.TicketCategories
            .AnyAsync(c =>
                c.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || c.Id != excludeId.Value));

        if (exists)
        {
            throw new InvalidOperationException(
                "Ya existe una categoría con ese nombre.");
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

    private static TicketCategoryResponseDto MapToResponse(
        TicketCategoryEntity category)
    {
        return new TicketCategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            DisplayOrder = category.DisplayOrder,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }
}

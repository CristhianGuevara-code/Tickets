
using HospitalTickets.Api.Data;
using HospitalTickets.Api.DTOs.AssetTypes;
using HospitalTickets.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalTickets.Api.Services.AssetTypes;

public class AssetTypeService
{
    private readonly AppDbContext _context;

    public AssetTypeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AssetTypeResponseDto>> GetAllAsync()
    {
        return await _context.AssetTypes
            .AsNoTracking()
            .OrderBy(at => at.Name)
            .Select(at => MapToResponse(at))
            .ToListAsync();
    }

    public async Task<AssetTypeResponseDto?> GetByIdAsync(Guid id)
    {
        var assetType = await _context.AssetTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(at => at.Id == id);

        return assetType is null ? null : MapToResponse(assetType);
    }

    public async Task<AssetTypeResponseDto> CreateAsync(
        CreateAssetTypeDto dto)
    {
        var name = NormalizeName(dto.Name);

        await EnsureNameIsAvailableAsync(name);

        var assetType = new AssetTypeEntity
        {
            Name = name,
            Description = NormalizeOptionalText(dto.Description)
        };

        _context.AssetTypes.Add(assetType);

        await _context.SaveChangesAsync();

        return MapToResponse(assetType);
    }

    public async Task<AssetTypeResponseDto?> UpdateAsync(
        Guid id,
        UpdateAssetTypeDto dto)
    {
        var assetType = await _context.AssetTypes
            .FirstOrDefaultAsync(at => at.Id == id);

        if (assetType is null)
            return null;

        var name = NormalizeName(dto.Name);

        await EnsureNameIsAvailableAsync(name, id);

        assetType.Name = name;
        assetType.Description = NormalizeOptionalText(dto.Description);
        assetType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponse(assetType);
    }

    public async Task<bool> SetActiveAsync(Guid id, bool isActive)
    {
        var assetType = await _context.AssetTypes
            .FirstOrDefaultAsync(at => at.Id == id);

        if (assetType is null)
            return false;

        if (assetType.IsActive == isActive)
            return true;

        assetType.IsActive = isActive;
        assetType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task EnsureNameIsAvailableAsync(
        string name,
        Guid? excludeId = null)
    {
        var exists = await _context.AssetTypes
            .AnyAsync(at =>
                at.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || at.Id != excludeId.Value));

        if (exists)
        {
            throw new InvalidOperationException(
                "Ya existe un tipo de activo con ese nombre.");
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

    private static AssetTypeResponseDto MapToResponse(
        AssetTypeEntity assetType)
    {
        return new AssetTypeResponseDto
        {
            Id = assetType.Id,
            Name = assetType.Name,
            Description = assetType.Description,
            IsActive = assetType.IsActive,
            CreatedAt = assetType.CreatedAt,
            UpdatedAt = assetType.UpdatedAt
        };
    }
}

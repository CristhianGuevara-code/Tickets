using HospitalTickets.Api.Constants;
using HospitalTickets.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalTickets.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        // ==========================================
        // ROLES
        // ==========================================

        var roles = new[]
        {
            new RoleEntity
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.Admin,
                Description = "Administrador del sistema",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new RoleEntity
            {
                Id = Guid.NewGuid(),
                Name = RoleNames.Technician,
                Description = "Técnico del departamento de informática",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        foreach (var role in roles)
        {
            var exists = await context.Roles
                .AnyAsync(r => r.Name == role.Name);

            if (!exists)
            {
                context.Roles.Add(role);
            }
        }

        // ==========================================
        // TICKET STATUSES
        // ==========================================

        var statuses = new[]
        {
            new TicketStatusEntity
            {
                Id = Guid.NewGuid(),
                Code = TicketStatusCodes.New,
                Name = "Nuevo",
                Description = "Ticket registrado y pendiente de atención",
                Color = "#3B82F6",
                IsActive = true,
                DisplayOrder = 1,
                CreatedAt = DateTime.UtcNow
            },
            new TicketStatusEntity
            {
                Id = Guid.NewGuid(),
                Code = TicketStatusCodes.InProgress,
                Name = "En proceso",
                Description = "Ticket actualmente en atención",
                Color = "#F59E0B",
                IsActive = true,
                DisplayOrder = 2,
                CreatedAt = DateTime.UtcNow
            },
            new TicketStatusEntity
            {
                Id = Guid.NewGuid(),
                Code = TicketStatusCodes.Resolved,
                Name = "Resuelto",
                Description = "El problema fue solucionado",
                Color = "#10B981",
                IsActive = true,
                DisplayOrder = 3,
                CreatedAt = DateTime.UtcNow
            },
            new TicketStatusEntity
            {
                Id = Guid.NewGuid(),
                Code = TicketStatusCodes.PendingConfirmation,
                Name = "Pendiente de confirmación",
                Description = "Pendiente de confirmación por parte del solicitante",
                Color = "#8B5CF6",
                IsActive = true,
                DisplayOrder = 4,
                CreatedAt = DateTime.UtcNow
            },
            new TicketStatusEntity
            {
                Id = Guid.NewGuid(),
                Code = TicketStatusCodes.Closed,
                Name = "Cerrado",
                Description = "Ticket finalizado y cerrado",
                Color = "#64748B",
                IsActive = true,
                DisplayOrder = 5,
                CreatedAt = DateTime.UtcNow
            },
            new TicketStatusEntity
            {
                Id = Guid.NewGuid(),
                Code = TicketStatusCodes.Cancelled,
                Name = "Cancelado",
                Description = "Ticket cancelado",
                Color = "#EF4444",
                IsActive = true,
                DisplayOrder = 6,
                CreatedAt = DateTime.UtcNow
            }
        };

        foreach (var status in statuses)
        {
            var exists = await context.TicketStatuses
                .AnyAsync(ts => ts.Code == status.Code);

            if (!exists)
            {
                context.TicketStatuses.Add(status);
            }
        }

        // ==========================================
        // SAVE CHANGES
        // ==========================================

        await context.SaveChangesAsync();
    }
}
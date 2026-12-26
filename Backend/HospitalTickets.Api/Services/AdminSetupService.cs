
using HospitalTickets.Api.Constants;
using HospitalTickets.Api.Data;
using HospitalTickets.Api.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace HospitalTickets.Api.Services;

public class AdminSetupService
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;

    public AdminSetupService(
        AppDbContext context,
        PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<bool> CreateInitialAdminAsync()
    {
        var adminRole = await _context.Roles
            .FirstOrDefaultAsync(role => role.Name == RoleNames.Admin);

        if (adminRole is null)
        {
            throw new InvalidOperationException(
                "No se encontró el rol ADMIN en la base de datos.");
        }

        var adminExists = await _context.Users
            .AnyAsync(user => user.RoleId == adminRole.Id);

        if (adminExists)
        {
            Console.WriteLine("Ya existe un usuario administrador.");
            return false;
        }

        Console.WriteLine();
        Console.WriteLine("====================================");
        Console.WriteLine(" CONFIGURACIÓN DEL ADMINISTRADOR");
        Console.WriteLine("====================================");

        Console.Write("Nombre completo: ");
        var fullName = Console.ReadLine()?.Trim();

        Console.Write("Correo electrónico: ");
        var email = Console.ReadLine()?.Trim();

        Console.Write("Contraseña: ");
        var password = ReadPassword();

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Todos los campos son obligatorios.");
            return false;
        }

        email = email.ToLowerInvariant();

        var emailExists = await _context.Users
            .AnyAsync(user => user.Email == email);

        if (emailExists)
        {
            Console.WriteLine("El correo electrónico ya está registrado.");
            return false;
        }

        var admin = new UserEntity
        {
            RoleId = adminRole.Id,
            FullName = fullName,
            Email = email,
            IsActive = true,
            MustChangePassword = false,
            CreatedAt = DateTime.UtcNow
        };

        admin.PasswordHash = _passwordService.HashPassword(
            admin,
            password
        );

        _context.Users.Add(admin);

        await _context.SaveChangesAsync();

        Console.WriteLine();
        Console.WriteLine("Administrador creado correctamente.");

        return true;
    }

    private static string ReadPassword()
    {
        var password = new StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }

        return password.ToString();
    }
}

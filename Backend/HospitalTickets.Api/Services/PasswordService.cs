using HospitalTickets.Api.Entities;
using Microsoft.AspNetCore.Identity;

namespace HospitalTickets.Api.Services;

public class PasswordService
{
    private readonly IPasswordHasher<UserEntity> _passwordHasher;

    public PasswordService(IPasswordHasher<UserEntity> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public string HashPassword(UserEntity user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(
        UserEntity user,
        string hashedPassword,
        string providedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            user,
            hashedPassword,
            providedPassword
        );

        return result != PasswordVerificationResult.Failed;
    }
}
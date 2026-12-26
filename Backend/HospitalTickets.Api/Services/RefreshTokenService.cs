
using System.Security.Cryptography;
using System.Text;

namespace HospitalTickets.Api.Services;

public class RefreshTokenService
{
    public string GenerateToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public string HashToken(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);

        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }

    public bool VerifyToken(string token, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(storedHash))
        {
            return false;
        }

        byte[] storedHashBytes;

        try
        {
            storedHashBytes = Convert.FromHexString(storedHash);
        }
        catch (FormatException)
        {
            return false;
        }

        var tokenBytes = Encoding.UTF8.GetBytes(token);
        var calculatedHash = SHA256.HashData(tokenBytes);

        return storedHashBytes.Length == calculatedHash.Length &&
               CryptographicOperations.FixedTimeEquals(
                   calculatedHash,
                   storedHashBytes
               );
    }
}

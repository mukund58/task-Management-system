using System.Text;

namespace TaskManagement.Data;

public sealed record JwtSettings(string Key, string Issuer, string Audience)
{
    public static JwtSettings Load(IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"];
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];

        if (string.IsNullOrWhiteSpace(key) ||
            string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException(
                "Set Jwt__Key, Jwt__Issuer, and Jwt__Audience in backend/.env or the environment.");
        }

        if (Encoding.UTF8.GetByteCount(key) < 32)
        {
            throw new InvalidOperationException("Jwt__Key must be at least 32 bytes long.");
        }

        return new JwtSettings(key, issuer, audience);
    }
}

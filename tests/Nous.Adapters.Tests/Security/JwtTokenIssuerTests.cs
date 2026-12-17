using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Nous.Adapters.External.Security;
using Nous.Application.Ports.Out;
using Nous.Domain.Users;

namespace Nous.Adapters.Tests.Security;

public class JwtTokenIssuerTests
{
    // Clave falsa, solo para las pruebas.
    private static readonly string Secret = new('x', 64);

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow => new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    }

    [Fact]
    public void Emite_un_token_firmado_con_los_claims_del_contrato()
    {
        var user = new User("ana@correo.com", "Ana Pérez", Role.Student, DateTimeOffset.UnixEpoch);

        var result = new JwtTokenIssuer(new JwtOptions(Secret), new FixedClock()).Issue(user);

        var parts = result.Token.Split('.');
        Assert.Equal(3, parts.Length);
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}"));
        Assert.Equal(Convert.ToBase64String(expected), Convert.ToBase64String(Decode(parts[2])));

        using var payload = JsonDocument.Parse(Decode(parts[1]));
        var claims = payload.RootElement;
        Assert.Equal(user.Id.ToString(), claims.GetProperty("sub").GetString());
        Assert.Equal("ana@correo.com", claims.GetProperty("email").GetString());
        Assert.Equal("Student", claims.GetProperty("role").GetString());
        Assert.Equal("nous-api-core", claims.GetProperty("iss").GetString());
        Assert.Equal(new FixedClock().UtcNow.AddHours(8), result.ExpiresAt);
        Assert.Equal(result.ExpiresAt.ToUnixTimeSeconds(), claims.GetProperty("exp").GetInt64());
    }

    [Fact]
    public void Rechaza_una_clave_corta()
    {
        Assert.Throws<InvalidOperationException>(() => new JwtTokenIssuer(new JwtOptions("corta"), new FixedClock()));
    }

    private static byte[] Decode(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(base64.PadRight(base64.Length + ((4 - (base64.Length % 4)) % 4), '='));
    }
}

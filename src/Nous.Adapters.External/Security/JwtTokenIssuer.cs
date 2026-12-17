using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Nous.Application.Ports.Out;
using Nous.Domain.Users;

namespace Nous.Adapters.External.Security;

/// <summary>Emite el JWT (HS256) que validan api-core, recommender y notifications.</summary>
public class JwtTokenIssuer : ITokenIssuer
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(8);

    private readonly byte[] _key;
    private readonly string _issuer;
    private readonly IClock _clock;

    public JwtTokenIssuer(JwtOptions options, IClock clock)
    {
        _key = Encoding.UTF8.GetBytes(options.Secret);
        if (_key.Length < 64)
        {
            throw new InvalidOperationException("JWT_SECRET debe tener al menos 64 caracteres");
        }

        _issuer = options.Issuer;
        _clock = clock;
    }

    public AccessToken Issue(User user)
    {
        // El JWT mide el tiempo en segundos enteros.
        var issuedAt = DateTimeOffset.FromUnixTimeSeconds(_clock.UtcNow.ToUnixTimeSeconds());
        var expiresAt = issuedAt.Add(Lifetime);

        var header = Encode(new { alg = "HS256", typ = "JWT" });
        var payload = Encode(new
        {
            iss = _issuer,
            sub = user.Id.ToString(),
            email = user.Email,
            role = user.Role.ToString(),
            iat = issuedAt.ToUnixTimeSeconds(),
            exp = expiresAt.ToUnixTimeSeconds()
        });

        var signature = Base64Url(HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes($"{header}.{payload}")));
        return new AccessToken($"{header}.{payload}.{signature}", expiresAt);
    }

    private static string Encode<T>(T value) => Base64Url(JsonSerializer.SerializeToUtf8Bytes(value));

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

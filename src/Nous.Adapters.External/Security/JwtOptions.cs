namespace Nous.Adapters.External.Security;

public record JwtOptions(string Secret, string Issuer = "nous-api-core");

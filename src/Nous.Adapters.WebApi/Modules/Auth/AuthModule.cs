using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Nous.Adapters.External.Security;
using Nous.Adapters.Persistence.Users;
using Nous.Application.Auth;
using Nous.Application.Ports.Out;
using Nous.Application.Users;

namespace Nous.Adapters.WebApi.Modules.Auth;

/// <summary>Registro del módulo Auth. Dueño: @ChrisOnfroy (CS-1). Solo el dueño edita este archivo.</summary>
public static class AuthModule
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        services.AddSingleton(provider =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var secret = configuration["JWT_SECRET"]
                         ?? throw new InvalidOperationException("Falta JWT_SECRET (ver .env.example)");
            return new JwtOptions(secret, configuration["JWT_ISSUER"] ?? "nous-api-core");
        });
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();

        services.AddIdentityPersistence();
        services.AddScoped<RegisterStudent>();
        services.AddScoped<Login>();
        services.AddScoped<GetCurrentUser>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<JwtOptions>(ConfigureJwtBearer);
        services.AddAuthorization();
        return services;
    }

    private static void ConfigureJwtBearer(JwtBearerOptions options, JwtOptions jwt)
    {
        // Conserva los nombres del contrato: sub, email y role.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateAudience = false,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "sub",
            RoleClaimType = "role"
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                return WriteProblemAsync(context.Response, 401, "unauthorized", "Inicia sesión para continuar");
            },
            OnForbidden = context =>
                WriteProblemAsync(context.Response, 403, "forbidden", "No tienes permiso para esta acción")
        };
    }

    private static Task WriteProblemAsync(HttpResponse response, int status, string type, string title)
    {
        response.StatusCode = status;
        return response.WriteAsJsonAsync(new ProblemDetails { Status = status, Type = type, Title = title });
    }
}

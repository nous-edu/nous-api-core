using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nous.Application.Auth;
using Nous.Application.Users;
using Nous.Domain.Users;

namespace Nous.Adapters.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(RegisterStudent registerStudent, Login login, GetCurrentUser getCurrentUser) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await registerStudent.ExecuteAsync(
            request.Email ?? string.Empty,
            request.Password ?? string.Empty,
            request.FullName ?? string.Empty,
            request.City,
            cancellationToken);
        return ToResponse(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await login.ExecuteAsync(request.Email ?? string.Empty, request.Password ?? string.Empty, cancellationToken);
        return ToResponse(result);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> MeAsync(CancellationToken cancellationToken)
    {
        var user = Guid.TryParse(User.FindFirst("sub")?.Value, out var userId)
            ? await getCurrentUser.ExecuteAsync(userId, cancellationToken)
            : null;

        return user is null ? Unauthorized() : ToResponse(user);
    }

    private static AuthResponse ToResponse(AuthResult result) =>
        new(result.Token, result.ExpiresAt.UtcDateTime, ToResponse(result.User));

    private static UserResponse ToResponse(User user) =>
        new(user.Id, user.Email, user.FullName, user.Role.ToString(), user.City);
}

public record RegisterRequest(string? Email, string? Password, string? FullName, string? City);

public record LoginRequest(string? Email, string? Password);

public record UserResponse(Guid Id, string Email, string FullName, string Role, string? City);

public record AuthResponse(string Token, DateTime ExpiresAt, UserResponse User);

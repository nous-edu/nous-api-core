using Nous.Application.Auth;
using Nous.Application.Users;
using Nous.Domain.Common;
using Nous.Domain.Users;

namespace Nous.Application.Tests.Auth;

public class AuthUseCasesTests
{
    private const string Email = "ana@correo.com";
    private const string Password = "Clave-de-prueba-1";

    private readonly FakeUserRepository _users = new();
    private readonly FakeTokenIssuer _tokens = new();

    private Task<AuthResult> Register(string email = Email) =>
        new RegisterStudent(_users, _tokens, new FakeClock()).ExecuteAsync(email, Password, "Ana Pérez");

    [Fact]
    public async Task Registra_un_estudiante_y_devuelve_el_token()
    {
        var result = await Register();

        Assert.Equal(Role.Student, result.User.Role);
        Assert.Equal($"token-{result.User.Id}", result.Token);
    }

    [Fact]
    public async Task No_registra_un_correo_repetido()
    {
        await Register();

        var error = await Assert.ThrowsAsync<DomainException>(() => Register("ANA@correo.com"));

        Assert.Equal("email_already_registered", error.Code);
    }

    [Fact]
    public async Task Inicia_sesion_con_credenciales_validas()
    {
        var registered = await Register();

        var result = await new Login(_users, _tokens).ExecuteAsync(Email, Password);

        Assert.Equal(registered.User.Id, result.User.Id);
    }

    [Theory]
    [InlineData(Email, "otra-clave")]
    [InlineData("nadie@correo.com", Password)]
    public async Task Rechaza_credenciales_invalidas(string email, string password)
    {
        await Register();

        var error = await Assert.ThrowsAsync<DomainException>(() => new Login(_users, _tokens).ExecuteAsync(email, password));

        Assert.Equal("invalid_credentials", error.Code);
    }

    [Fact]
    public async Task Devuelve_el_usuario_actual()
    {
        var registered = await Register();

        var user = await new GetCurrentUser(_users).ExecuteAsync(registered.User.Id);

        Assert.Equal(Email, user?.Email);
    }
}

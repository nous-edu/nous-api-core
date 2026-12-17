using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Nous.Application.Ports.Out;

namespace Nous.Adapters.Persistence.Users;

public static class IdentityRegistration
{
    public static IServiceCollection AddIdentityPersistence(this IServiceCollection services)
    {
        services.AddIdentityCore<IdentityAccount>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<NousDbContext>();

        services.AddScoped<IUserRepository, IdentityUserRepository>();
        return services;
    }
}

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Perdios.Application.Auth;
using Perdios.Application.Menu;
using Perdios.Application.Permissions;
using Perdios.Application.Roles;
using Perdios.Application.SiteSettings;
using Perdios.Application.Users;

namespace Perdios.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<ISiteSettingService, SiteSettingService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;
using Repositories.SSOServices.Interfaces;

namespace Repositories.SSOServices
{
    public static class _ConfigSSOServices
    {
        public static IServiceCollection AddSSOService(this IServiceCollection services)
        {
            services.AddScoped<IApiResourceServices, ApiResourceServices>();
            services.AddScoped<IApiScopeServices, ApiScopeServices>();
            services.AddScoped<IAspNetRolesServices, AspNetRolesServices>();
            services.AddScoped<IAspNetUsersServices, AspNetUsersServices>();
            services.AddScoped<IAspNetUserRolesServices, AspNetUserRolesServices>();
            services.AddScoped<IClientServices, ClientServices>();
            services.AddScoped<IIdentityResourceServices, IdentityResourceServices>();

            services.AddScoped<IAccServiceServices, AccServiceServices>();

            return services;
        }
    }
}

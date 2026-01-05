using Autofac;
using Utilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SSO.ApiServices;

namespace SSO
{
    public static class ConfigurationHelper
    {
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration Configuration)
        {
            _configuration = Configuration;
        }

        public static IConfiguration GetAppSettings()
        {
            return _configuration;
        }

        public static void DependencyInjectionConfig(IServiceCollection services)
        {
            services.AddScoped<IApiUrlConfiguration, ApiUrlConfiguration>();
            services.AddScoped<IApiResourceService, ApiResourceService>();
            services.AddScoped<IApiScopeService, ApiScopeService>();
            services.AddScoped<IAspNetUserRolesService, AspNetUserRolesService>();
            services.AddScoped<IAspNetUsersService, AspNetUsersService>();
            services.AddScoped<IAspNetRolesService, AspNetRolesService>();
            services.AddScoped<IClientService, ClientService>();
            services.AddScoped<IIdentityResourceService, IdentityResourceService>();
            services.AddScoped<ITokenService, TokenService>();
        }

        // Khai báo đăng ký IRepository
        public static void AutofacDependencyConfig(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(typeof(TokenService).Assembly).Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces();
            // Với các trường hợp ngoại lệ
        }
    }
}

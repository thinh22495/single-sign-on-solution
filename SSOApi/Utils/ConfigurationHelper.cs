using Autofac;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System;
using Utilities;
using Models.Entities;

namespace SSOApi.Utils
{
    public static class ConfigurationHelper
    {
        private static IConfiguration _configuration;

        public static void Initialize(IConfiguration Configuration)
        {
            _configuration = Configuration;
        }

        // Tthông tin Services Collection
        public static void ServicesConfig(IServiceCollection services)
        {
            #region Common

            services.AddControllers();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "API SSO",
                    Description = "API SSO",
                    TermsOfService = new Uri("http://10.32.4.150:8002/index.html"),
                    Contact = new OpenApiContact
                    {
                        Name = "VHEC",
                        Email = "",
                        Url = new Uri("https://vhec.vn/"),
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Single-Sign-On",
                        Url = new Uri("https://vhec.vn/"),
                    }
                });
                c.DocInclusionPredicate((name, api) => true);
            });
            #endregion Common

            services.AddScoped<IPasswordHasher<AspNetUsers>, PasswordHasher<AspNetUsers>>();
            //services.AddScoped<IUserStore<AspNetUsers>, AspNetUserStore<AspNetUsers>>();
            services.AddScoped<UserManager<AspNetUsers>>();
            services.AddScoped<SignInManager<AspNetUsers>>();

            var emailSettings = _configuration.GetSection("EmailSettings").Get<EmailSettings>();
            services.AddSingleton(emailSettings);

            services.AddScoped<IEmailHelper, EmailHelper>();
        }

        public static IConfiguration GetAppSettings()
        {
            return _configuration;
        }

        // Khai báo đăng ký IRepository
        public static void AutofacDependencyConfig(ContainerBuilder builder)
        {
            //builder.RegisterAssemblyTypes(typeof(BaseRepository).Assembly).Where(t => t.Name.EndsWith("Repository")).AsImplementedInterfaces();
            // Với các trường hợp ngoại lệ
            //builder.RegisterType<AppConfiguration>().As<IAppConfiguration>();
            builder.RegisterType<PasswordHasher<AspNetUsers>>().As<IPasswordHasher<AspNetUsers>>();
            builder.RegisterType<UserManager<AspNetUsers>>();

        }
    }
}

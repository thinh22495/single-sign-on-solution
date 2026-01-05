using IdentityServer4.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Models.Data;
using Models.Entities;
using Repositories.Extensions;
using Repositories.SSOServices;
using SSO.Utils;
using System;
using System.Linq;
using System.Reflection;

namespace SSO
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public IWebHostEnvironment Environment { get; }
        public IConfiguration Configuration { get; }

        public Startup(IWebHostEnvironment environment, IConfiguration configuration)
        {
            Environment = environment;
            Configuration = configuration;
        }
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigurationHelper.Initialize(Configuration);
            ConfigurationHelper.DependencyInjectionConfig(services);

            var migrationsAssembly = typeof(Startup).GetTypeInfo().Assembly.GetName().Name;
            string connectionString = Configuration.GetConnectionString("DBConnection");

            services.AddControllersWithViews();
            services.AddBaseExtention(Configuration);

            services.AddSSOService();


            services.AddIdentityServer()
            .AddConfigurationStore(options =>
            {
                options.ConfigureDbContext = b => b.UseNpgsql(connectionString,
                    sql => sql.MigrationsAssembly(migrationsAssembly));
            })
            .AddOperationalStore(options =>
            {
                options.ConfigureDbContext = b => b.UseNpgsql(connectionString,
                    sql => sql.MigrationsAssembly(migrationsAssembly));
            })
            .AddDeveloperSigningCredential()
            .AddAspNetIdentity<AspNetUsers>()
            .AddProfileService<ProfileService>();

            services.ConfigureApplicationCookie(config =>
            {
                //config.Cookie.Name = "sso.cks";
                config.Cookie.HttpOnly = false;
                config.ExpireTimeSpan = TimeSpan.FromDays(14);
                config.Cookie.SameSite = SameSiteMode.Lax;
                config.Cookie.SecurePolicy = CookieSecurePolicy.None;
            });

            services.AddSingleton<ICorsPolicyService>((container) => {
                var logger = container.GetRequiredService<ILogger<DefaultCorsPolicyService>>();
                return new DefaultCorsPolicyService(logger)
                {
                    AllowedOrigins = { 
                        "http://localhost:3000", 
                        "http://10.32.4.150", 
                        "http://10.32.4.150:81",
                        "http://10.32.4.151", 
                        "http://10.32.4.151:81",
                        "http://10.32.4.111", 
                        "http://localhost:4001",
                        "http://kaikei.vhec.vn"}
                };
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseIdentityServer();
            app.UseAuthorization();
            app.UseAuthentication();
            app.Use(async (context, next) => {
                await next.Invoke();
                //handle response
                //you may also need to check the request path to check whether it requests image
                if (context.User.Identity.IsAuthenticated)
                {
                    var userName = context.User.Identity.Name;
                    //retrieve uer by userName
                    using (var dbContext = context.RequestServices.GetRequiredService<IdentityServerDbContext>())
                    {
                        var user = dbContext.AspNetUsers.Where(u => u.UserName == userName).FirstOrDefault();
                        user.LastAccessed = DateTime.Now;
                        dbContext.Update(user);
                        dbContext.SaveChanges();
                    }
                }
            });
            app.InitializeDatabase();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });
        }
    }
}

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Swashbuckle.AspNetCore.SwaggerUI;
using Repositories.Extensions;
using SSOApi.Utils;
using Repositories.SSOServices;
using Microsoft.AspNetCore.Identity;
using Models;
using IdentityServer4.Services;
using Microsoft.Extensions.Logging;
using Utilities;
using Autofac.Core;

namespace SSOApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddRazorPages();

            services.AddBaseExtention(Configuration);
            services.AddSSOService();

            services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            services.AddScoped<IEmailHelper, EmailHelper>();

            ConfigurationHelper.Initialize(Configuration);
            ConfigurationHelper.ServicesConfig(services);

            //var emailSettings = Configuration.GetSection("EmailSettings").Get<EmailSettings>();
            //services.AddSingleton(emailSettings);

            //services.AddScoped<IEmailHelper, EmailHelper>();

            //services.AddSingleton<ICorsPolicyService>((container) => {
            //    var logger = container.GetRequiredService<ILogger<DefaultCorsPolicyService>>();
            //    return new DefaultCorsPolicyService(logger)
            //    {
            //        AllowedOrigins = { "http://localhost:3000", "http://10.32.4.150", "http://10.32.4.151" }
            //    };
            //});


            services.AddCors(builder =>
            {
                builder.AddPolicy(
                    name: "_myAllowOrigins",
                    policy =>
                    {
                        policy.AllowAnyHeader();
                        policy.AllowAnyMethod();
                        policy.AllowAnyOrigin();
                    }
                    );
            });

            // Add AutofacDependencyConfig
            //var containerBuilder = new ContainerBuilder();
            //ConfigurationHelper.AutofacDependencyConfig(containerBuilder);
            //containerBuilder.Populate(services);
            //return new AutofacServiceProvider(containerBuilder.Build());
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                //app.UseExceptionHandler("/Error");
                //// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                //app.UseHsts();
            }
            app.UseSwagger(options =>
            {
                options.SerializeAsV2 = true; //Suppport Swagger JSON in version 2.0 of the specification-officially called the OpenAPI Specification.
            });
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("swagger/v1/swagger.json", "Api SSO");
                c.RoutePrefix = string.Empty;
                c.DocExpansion(DocExpansion.None);
                c.EnableFilter();
            });
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("_myAllowOrigins");
            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                //endpoints.MapRazorPages();
                endpoints.MapDefaultControllerRoute();
            });

           

        }
    }
}

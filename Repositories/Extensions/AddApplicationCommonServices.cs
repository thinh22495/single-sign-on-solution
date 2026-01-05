using IdentityModel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Models.Data;
using Repositories.Interfaces;
using System;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using Repositories.SSOServices;
using IdentityServer4.EntityFramework.Entities;
using Repositories.SSOServices.Interfaces;
using System.Collections.Generic;
using System.Xml.Linq;
using IdentityServer4.Services;
using Models.Entities;

namespace Repositories.Extensions
{
    public static class AddApplicationCommonServices
    {

        public static void InitializeDatabase(this IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<IdentityServerDbContext>();

                // auto migration
                // context.Database.MigrateAsync();

                #region Register default admin
                var userMgr = serviceScope.ServiceProvider.GetRequiredService<UserManager<AspNetUsers>>();
                var dataAdmin = userMgr.FindByNameAsync("admin").Result;
                if (dataAdmin == null)
                {
                    dataAdmin = new AspNetUsers
                    {
                        UserName = "admin",
                        Email = "admin@vhec.com",
                        EmailConfirmed = true,
                        LastAccessed = DateTime.Now,    
                    };
                    var result = userMgr.CreateAsync(dataAdmin, "Abc@123").Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }

                    result = userMgr.AddClaimsAsync(dataAdmin, new Claim[]{
                            new Claim(JwtClaimTypes.Name, "System Admin"),
                            new Claim(JwtClaimTypes.GivenName, "Admin"),
                            new Claim(JwtClaimTypes.FamilyName, "System"),
                        }).Result;
                    if (!result.Succeeded)
                    {
                        throw new Exception(result.Errors.First().Description);
                    }
                }
                #endregion
                var identityResourceServices = serviceScope.ServiceProvider.GetRequiredService<IIdentityResourceServices>();
                var exist = identityResourceServices.CheckExist();
                if (exist == 0)
                {
                    identityResourceServices.Create(new IdentityResource()
                    {
                        Name = "openid",
                        DisplayName = "openid",
                        Description = "openid",
                        UserClaims = new List<IdentityResourceClaim>() { new IdentityResourceClaim() { IdentityResourceId = 1, Type = "name" }, new IdentityResourceClaim() { IdentityResourceId = 1, Type = "email" } }
                    });
                    identityResourceServices.Create(new IdentityResource() { 
                                                                                Name = "profile", DisplayName = "profile", Description = "profile" ,
                                                                                UserClaims = new List<IdentityResourceClaim>() { 
                                                                                    new IdentityResourceClaim() { IdentityResourceId = 2, Type = "phone_number" },
                                                                                    new IdentityResourceClaim() { IdentityResourceId = 2, Type = "org_id" },
                                                                                    new IdentityResourceClaim() { IdentityResourceId = 2, Type = "org_parent_id" }
                                                                                } 
                                                                            });
                    identityResourceServices.Create(new IdentityResource() { Name = "phone", DisplayName = "phone", Description = "phone" });
                }

            }
        }

        public static IServiceCollection AddUnitOfWork<TContext>(this IServiceCollection services) where TContext : DbContext
        {
            services.AddScoped<IBaseService, BaseService>();

            services.AddScoped<IRepositoryFactory, BaseUnitOfWork<TContext>>();
            services.AddScoped<IUnitOfWork, BaseUnitOfWork<TContext>>();
            services.AddScoped<IUnitOfWork<TContext>, BaseUnitOfWork<TContext>>();

            return services;
        }
        
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            // Databse
            var connectionString = configuration.GetConnectionString("DBConnection");

            // Core
            var migrationsAssemblyCore = typeof(IdentityServerDbContext).GetTypeInfo().Assembly.GetName().Name;
            services.AddDbContext<IdentityServerDbContext>(builder =>
            {
                builder.UseNpgsql(connectionString, sql => sql.MigrationsAssembly(migrationsAssemblyCore));
                builder.LogTo(Console.WriteLine);
            });

            services.AddIdentity<AspNetUsers, AspNetRoles>()
              .AddEntityFrameworkStores<IdentityServerDbContext>()
              .AddDefaultTokenProviders();

            services.AddScoped<UserManager<AspNetUsers>>();
            services.AddScoped<SignInManager<AspNetUsers>>();
            services.AddScoped<IIdentityResourceServices, IdentityResourceServices>();

            return services;
        }

        public static IServiceCollection AddBaseExtention(this IServiceCollection services, IConfiguration configuration)
        {
            // Register unit of work
            services.AddUnitOfWork<IdentityServerDbContext>();

            services.AddDatabase(configuration);
            
            services.AddAutoMapper(typeof(MapperProfile));

            return services;
        }
    }
}

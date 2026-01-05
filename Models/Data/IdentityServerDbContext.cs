using Infrastructure.Database.Configurations.Accounting;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models.Data.Configurations.IdentityServer;
using Models.Entities;
using System;

namespace Models.Data
{
    public class IdentityServerDbContext : IdentityDbContext<AspNetUsers, AspNetRoles, string>
    {
        public IdentityServerDbContext(DbContextOptions<IdentityServerDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        //}

        public virtual DbSet<AspNetUsers>? AspNetUsers { get; set; }
        public virtual DbSet<ForgotPassword>? ForgotPassword { get; set; }
        public virtual DbSet<AccService>? AccService { get; set; }
        public virtual DbSet<OrganizationInfo>? OrganizationInfo { get; set; }
        public virtual DbSet<SystemInfo>? SystemInfo { get; set; }


        #region Uncomment this to create migration and update database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Configure using Fluent API
            #region Users
            modelBuilder.ApplyConfiguration(new AspNetUserConfiguration());
            modelBuilder.ApplyConfiguration(new AspNetRoleConfiguration());
            modelBuilder.ApplyConfiguration(new AspNetRoleClaimConfiguration());
            modelBuilder.ApplyConfiguration(new AspNetUserClaimConfiguration());
            modelBuilder.ApplyConfiguration(new AspNetUserLoginConfiguration());
            modelBuilder.ApplyConfiguration(new AspNetUserRoleConfiguration());
            modelBuilder.ApplyConfiguration(new AspNetUserTokenConfiguration());
            #endregion Users

            #region Config
            modelBuilder.ApplyConfiguration(new ApiResourceConfiguration());
            modelBuilder.ApplyConfiguration(new ApiResourceClaimConfiguration());
            modelBuilder.ApplyConfiguration(new ApiResourcePropertyConfiguration());
            modelBuilder.ApplyConfiguration(new ApiResourceScopeConfiguration());
            modelBuilder.ApplyConfiguration(new ApiResourceSecretConfiguration());
            modelBuilder.ApplyConfiguration(new ApiScopeConfiguration());
            modelBuilder.ApplyConfiguration(new ApiScopeClaimConfiguration());
            modelBuilder.ApplyConfiguration(new ApiScopePropertyConfiguration());
            modelBuilder.ApplyConfiguration(new ClientConfiguration());
            modelBuilder.ApplyConfiguration(new ClientClaimConfiguration());
            modelBuilder.ApplyConfiguration(new ClientCorsOriginConfiguration());
            modelBuilder.ApplyConfiguration(new ClientGrantTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ClientIdPRestrictionConfiguration());
            modelBuilder.ApplyConfiguration(new ClientPostLogoutRedirectUriConfiguration());
            modelBuilder.ApplyConfiguration(new ClientPropertyConfiguration());
            modelBuilder.ApplyConfiguration(new ClientRedirectUriConfiguration());
            modelBuilder.ApplyConfiguration(new ClientScopeConfiguration());
            modelBuilder.ApplyConfiguration(new ClientSecretConfiguration());
            modelBuilder.ApplyConfiguration(new IdentityResourceConfiguration());
            modelBuilder.ApplyConfiguration(new IdentityResourceClaimConfiguration());
            modelBuilder.ApplyConfiguration(new IdentityResourcePropertyConfiguration());
            #endregion Config

            #region Persisted Grant
            modelBuilder.ApplyConfiguration(new DeviceCodeConfiguration());
            modelBuilder.ApplyConfiguration(new PersistedGrantConfiguration());
            #endregion Persisted Grant

            #region ForgotPassword
            modelBuilder.ApplyConfiguration(new ForgotPasswordConfiguration());
            #endregion

            modelBuilder.ApplyConfiguration(new AccServicesConfiguration());
            modelBuilder.ApplyConfiguration(new OrganizationInfoConfiguration());
            modelBuilder.ApplyConfiguration(new SystemInfoConfiguration());
        }
        #endregion Uncomment this to create migration and update database
    }
}

using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiScopeConfiguration : IEntityTypeConfiguration<ApiScope>
    {
        public void Configure(EntityTypeBuilder<ApiScope> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.Description).HasMaxLength(1000);
            builder.Property(t => t.DisplayName).HasMaxLength(200);
            builder.Property(t => t.Emphasize);
            builder.Property(t => t.Enabled);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Required);
            builder.Property(t => t.ShowInDiscoveryDocument);

            builder.ToTable("ApiScopes").HasKey(t => t.Id);
        }
    }
}

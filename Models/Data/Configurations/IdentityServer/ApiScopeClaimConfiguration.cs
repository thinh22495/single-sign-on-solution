using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiScopeClaimConfiguration : IEntityTypeConfiguration<ApiScopeClaim>
    {
        public void Configure(EntityTypeBuilder<ApiScopeClaim> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ScopeId);
            builder.Property(t => t.Type).IsRequired().HasMaxLength(200);
            builder.ToTable("ApiScopeClaims").HasKey(t => t.Id);
        }

    }
}

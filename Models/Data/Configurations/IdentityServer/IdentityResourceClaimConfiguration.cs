using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class IdentityResourceClaimConfiguration : IEntityTypeConfiguration<IdentityResourceClaim>
    {
        public void Configure(EntityTypeBuilder<IdentityResourceClaim> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.IdentityResourceId);
            builder.Property(t => t.Type).IsRequired().HasMaxLength(200);

            builder.ToTable("IdentityResourceClaims").HasKey(t => t.Id);

        }

    }
}

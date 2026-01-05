using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiResourceClaimConfiguration : IEntityTypeConfiguration<ApiResourceClaim>
    {
        public void Configure(EntityTypeBuilder<ApiResourceClaim> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ApiResourceId);
            builder.Property(t => t.Type).IsRequired().HasMaxLength(200);

            builder.ToTable("ApiResourceClaims").HasKey(t => t.Id);
        }

    }
}

using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientClaimConfiguration : IEntityTypeConfiguration<ClientClaim>
    {
        public void Configure(EntityTypeBuilder<ClientClaim> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ClientId);
            builder.Property(t => t.Type).IsRequired().HasMaxLength(250);
            builder.Property(t => t.Value).IsRequired().HasMaxLength(250);

            builder.ToTable("ClientClaims").HasKey(t => t.Id);
        }

    }
}

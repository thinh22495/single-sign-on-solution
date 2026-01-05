using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientCorsOriginConfiguration : IEntityTypeConfiguration<ClientCorsOrigin>
    {
        public void Configure(EntityTypeBuilder<ClientCorsOrigin> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ClientId);
            builder.Property(t => t.Origin).IsRequired().HasMaxLength(150);

            builder.ToTable("ClientCorsOrigins").HasKey(t => t.Id);

        }
    }

}

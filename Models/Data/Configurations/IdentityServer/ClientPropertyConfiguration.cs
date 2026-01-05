using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientPropertyConfiguration : IEntityTypeConfiguration<ClientProperty>
    {
        public void Configure(EntityTypeBuilder<ClientProperty> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ClientId);
            builder.Property(t => t.Key).IsRequired().HasMaxLength(250);
            builder.Property(t => t.Value).IsRequired().HasMaxLength(2000);

            builder.ToTable("ClientProperties").HasKey(t => t.Id);

        }

    }
}

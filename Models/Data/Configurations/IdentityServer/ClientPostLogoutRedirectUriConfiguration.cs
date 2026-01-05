using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientPostLogoutRedirectUriConfiguration : IEntityTypeConfiguration<ClientPostLogoutRedirectUri>
    {
        public void Configure(EntityTypeBuilder<ClientPostLogoutRedirectUri> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ClientId);
            builder.Property(t => t.PostLogoutRedirectUri).IsRequired().HasMaxLength(2000);

            builder.ToTable("ClientPostLogoutRedirectUris").HasKey(t => t.Id);

        }

    }
}

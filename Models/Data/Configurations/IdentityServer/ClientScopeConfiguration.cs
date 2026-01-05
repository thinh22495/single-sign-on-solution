using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientScopeConfiguration : IEntityTypeConfiguration<ClientScope>
    {
        public void Configure(EntityTypeBuilder<ClientScope> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ClientId);
            builder.Property(t => t.Scope);

            builder.ToTable("ClientScopes").HasKey(t => t.Id);

        }

    }
}

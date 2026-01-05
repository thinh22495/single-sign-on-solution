using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ClientIdPRestrictionConfiguration : IEntityTypeConfiguration<ClientIdPRestriction>
    {
        public void Configure(EntityTypeBuilder<ClientIdPRestriction> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ClientId);
            builder.Property(t => t.Provider).IsRequired().HasMaxLength(200);

            builder.ToTable("ClientIdPRestrictions").HasKey("Id");

        }

    }
}

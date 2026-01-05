using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class IdentityResourceConfiguration : IEntityTypeConfiguration<IdentityResource>
    {
        public void Configure(EntityTypeBuilder<IdentityResource> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.Created);
            builder.Property(t => t.Description);
            builder.Property(t => t.DisplayName);
            builder.Property(t => t.Emphasize);
            builder.Property(t => t.Enabled);
            builder.Property(t => t.Name);
            builder.Property(t => t.NonEditable);
            builder.Property(t => t.Required);
            builder.Property(t => t.ShowInDiscoveryDocument);
            builder.Property(t => t.Updated);

            builder.ToTable("IdentityResources").HasKey(t => t.Id);
        }

    }
}

using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class IdentityResourcePropertyConfiguration : IEntityTypeConfiguration<IdentityResourceProperty>
    {
        public void Configure(EntityTypeBuilder<IdentityResourceProperty> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.IdentityResourceId);
            builder.Property(t => t.Key);
            builder.Property(t => t.Value);

            builder.ToTable("IdentityResourceProperties").HasKey(t => t.Id);
        }

    }
}

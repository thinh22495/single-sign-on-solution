using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiResourcePropertyConfiguration : IEntityTypeConfiguration<ApiResourceProperty>
    {
        public void Configure(EntityTypeBuilder<ApiResourceProperty> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ApiResourceId);
            builder.Property(t => t.Key).IsRequired().HasMaxLength(250);
            builder.Property(t => t.Value).IsRequired().HasMaxLength(2000);
            builder.HasIndex(t => t.ApiResourceId);

            builder.ToTable("ApiResourceProperties").HasKey(t => t.Id);
        }

    }
}

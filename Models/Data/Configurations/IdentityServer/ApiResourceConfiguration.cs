using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiResourceConfiguration : IEntityTypeConfiguration<ApiResource>
    {
        public void Configure(EntityTypeBuilder<ApiResource> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.AllowedAccessTokenSigningAlgorithms).HasMaxLength(100);
            builder.Property(t => t.Created);
            builder.Property(t => t.Description).HasMaxLength(1000);
            builder.Property(t => t.DisplayName).HasMaxLength(200);
            builder.Property(t => t.Enabled);
            builder.Property(t => t.LastAccessed);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(200);
            builder.Property(t => t.NonEditable);
            builder.Property(t => t.ShowInDiscoveryDocument);
            builder.Property(t => t.Updated);


            builder.ToTable("ApiResources").HasKey(x => x.Id);
        }
    }

}

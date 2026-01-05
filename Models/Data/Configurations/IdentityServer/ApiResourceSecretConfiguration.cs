using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiResourceSecretConfiguration : IEntityTypeConfiguration<ApiResourceSecret>
    {
        public void Configure(EntityTypeBuilder<ApiResourceSecret> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ApiResourceId);
            builder.Property(t => t.Created);
            builder.Property(t => t.Description).HasMaxLength(1000);
            builder.Property(t => t.Expiration);
            builder.Property(t => t.Type).IsRequired().HasMaxLength(250);
            builder.Property(t => t.Value).IsRequired().HasMaxLength(4000);

            builder.ToTable("ApiResourceSecrets").HasKey(t => t.Id);

        }

    }
}

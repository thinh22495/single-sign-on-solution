using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiScopePropertyConfiguration : IEntityTypeConfiguration<ApiScopeProperty>
    {
        public void Configure(EntityTypeBuilder<ApiScopeProperty> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.Key).IsRequired().HasMaxLength(250);
            builder.Property(t => t.ScopeId);
            builder.Property(t => t.Value).IsRequired().HasMaxLength(2000);

            builder.ToTable("ApiScopeProperties").HasKey(t => t.Id);

        }

    }
}

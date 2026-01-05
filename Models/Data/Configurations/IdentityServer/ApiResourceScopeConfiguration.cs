using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class ApiResourceScopeConfiguration : IEntityTypeConfiguration<ApiResourceScope>
    {
        public void Configure(EntityTypeBuilder<ApiResourceScope> builder)
        {
            builder.Property(t => t.Id);
            builder.Property(t => t.ApiResourceId);
            builder.Property(t => t.Scope).IsRequired().HasMaxLength(200);

            builder.ToTable("ApiResourceScopes").HasKey(t => t.Id);
        }

    }
}

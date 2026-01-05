using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetRoleClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityRoleClaim<string>> builder)
        {
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.ClaimType);
            builder.Property(t => t.ClaimValue);
            builder.Property(t => t.RoleId).IsRequired();
            builder.HasKey(t => t.Id);
            builder.HasIndex(t => t.RoleId);
            builder.ToTable("AspNetRoleClaims").HasKey(x => x.Id);
        }

    }
}

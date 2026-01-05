using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetUserClaimConfiguration : IEntityTypeConfiguration<IdentityUserClaim<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserClaim<string>> builder)
        {
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.ClaimType);
            builder.Property(t => t.ClaimValue);
            builder.Property(t => t.UserId).IsRequired();

            builder.ToTable("AspNetUserClaims").HasKey(x => x.Id);

        }

    }
}

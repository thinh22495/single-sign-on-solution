using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetUserTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserToken<string>> builder)
        {
            builder.Property(t => t.UserId);
            builder.Property(t => t.LoginProvider);
            builder.Property(t => t.Name);
            builder.Property(t => t.Value);
            builder.ToTable("AspNetUserTokens").HasKey(x => new { x.UserId, x.LoginProvider, x.Name });
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetUserLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserLogin<string>> builder)
        {
            builder.Property(t => t.LoginProvider);
            builder.Property(t => t.ProviderKey);
            builder.Property(t => t.ProviderDisplayName);
            builder.Property(t => t.UserId).IsRequired();
            builder.ToTable("AspNetUserLogins").HasKey(x => new { x.LoginProvider, x.ProviderKey });

        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetUserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.Property(t => t.UserId);
            builder.Property(t => t.RoleId);
            builder.ToTable("AspNetUserRoles").HasKey(x => new { x.UserId, x.RoleId });

        }
    }
}

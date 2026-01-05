using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetRoleConfiguration : IEntityTypeConfiguration<AspNetRoles>
    {
        public void Configure(EntityTypeBuilder<AspNetRoles> builder)
        {
            builder.Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();
            builder.Property(t => t.ConcurrencyStamp).IsConcurrencyToken();
            builder.Property(t => t.Name).IsRequired().HasMaxLength(256);
            builder.Property(t => t.NormalizedName).IsRequired().HasMaxLength(256);
            builder.ToTable(nameof(AspNetRoles)).HasKey(t => t.Id);
        }
    }
}

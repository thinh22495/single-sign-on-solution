using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entities;

namespace Models.Data.Configurations.IdentityServer
{
    public class AspNetUserConfiguration : IEntityTypeConfiguration<AspNetUsers>
    {
        public void Configure(EntityTypeBuilder<AspNetUsers> builder)
        {
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.AccessFailedCount);
            builder.Property(t => t.ConcurrencyStamp).IsConcurrencyToken();
            builder.Property(t => t.Email).HasMaxLength(256);
            builder.Property(t => t.EmailConfirmed);
            builder.Property(t => t.LockoutEnabled);
            builder.Property(t => t.LockoutEnd);
            builder.Property(t => t.NormalizedEmail).HasMaxLength(256);
            builder.Property(t => t.NormalizedUserName).HasMaxLength(256);
            builder.Property(t => t.PasswordHash);
            builder.Property(t => t.PhoneNumber);
            builder.Property(t => t.PhoneNumberConfirmed);
            builder.Property(t => t.SecurityStamp);
            builder.Property(t => t.TwoFactorEnabled);
            builder.Property(t => t.UserName).HasMaxLength(256);
            builder.ToTable(nameof(AspNetUsers)).HasKey(t => t.Id);
        }
    }
}

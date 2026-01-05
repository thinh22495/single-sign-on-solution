using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class PersistedGrantConfiguration : IEntityTypeConfiguration<PersistedGrant>
    {
        public void Configure(EntityTypeBuilder<PersistedGrant> builder)
        {
            builder.Property(t => t.Key).HasMaxLength(200);
            builder.Property(t => t.ClientId).IsRequired().HasMaxLength(200);
            builder.Property(t => t.ConsumedTime);
            builder.Property(t => t.CreationTime);
            builder.Property(t => t.Data).IsRequired().HasMaxLength(50000);
            builder.Property(t => t.Description).HasMaxLength(200);
            builder.Property(t => t.Expiration);
            builder.Property(t => t.SessionId).HasMaxLength(100);
            builder.Property(t => t.SubjectId).HasMaxLength(200);

            builder.ToTable("PersistedGrants").HasKey(t => t.Key);
        }
    }
}

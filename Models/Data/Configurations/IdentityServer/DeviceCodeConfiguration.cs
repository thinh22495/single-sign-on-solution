using IdentityServer4.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Models.Data.Configurations.IdentityServer
{
    public class DeviceCodeConfiguration : IEntityTypeConfiguration<DeviceFlowCodes>
    {
        public void Configure(EntityTypeBuilder<DeviceFlowCodes> builder)
        {
            builder.Property(t => t.UserCode).HasMaxLength(200);
            builder.Property(t => t.ClientId).IsRequired().HasMaxLength(200);
            builder.Property(t => t.CreationTime);
            builder.Property(t => t.Data).IsRequired().HasMaxLength(50000);
            builder.Property(t => t.Description).HasMaxLength(200);
            builder.Property(t => t.DeviceCode).IsRequired().HasMaxLength(200);
            builder.Property(t => t.Expiration).IsRequired();
            builder.Property(t => t.SessionId).HasMaxLength(100);
            builder.Property(t => t.SubjectId).HasMaxLength(200);

            builder.ToTable("DeviceCodes").HasKey(t => t.UserCode);
        }
    }
}

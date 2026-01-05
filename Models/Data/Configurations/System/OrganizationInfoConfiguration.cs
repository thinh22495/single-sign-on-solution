using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Constant;
using Models.Entities;

namespace Infrastructure.Database.Configurations.Accounting
{
    public class OrganizationInfoConfiguration : IEntityTypeConfiguration<OrganizationInfo>
    {
        public void Configure(EntityTypeBuilder<OrganizationInfo> builder)
        {
            builder.ToTable(ConstantAccounting.TABLE_NAME_ORGANIZATION_INFO, ConstantAccounting.SCHEMA_DB);

            builder.Property(s => s.org_name).IsRequired().HasMaxLength(ConstantAccounting.MAX_LENGHT);
            builder.Property(s => s.org_abb_name).IsRequired();
            builder.Property(s => s.email).IsRequired();
            builder.Property(s => s.tel).HasDefaultValue(null).ValueGeneratedNever();
            builder.Property(s => s.representative).HasDefaultValue(null).ValueGeneratedNever();
            builder.Property(s => s.acc_version).HasDefaultValue(null).ValueGeneratedNever();
            builder.Property(s => s.status).HasDefaultValue(false).ValueGeneratedNever();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Constant;
using Models.Entities;

namespace Infrastructure.Database.Configurations.Accounting
{
    public class SystemInfoConfiguration : IEntityTypeConfiguration<SystemInfo>
    {
        public void Configure(EntityTypeBuilder<SystemInfo> builder)
        {
            builder.ToTable(ConstantAccounting.TABLE_NAME_SYSTEM_INFO, ConstantAccounting.SCHEMA_DB);

            builder.Property(s => s.org_name).IsRequired().HasMaxLength(ConstantAccounting.MAX_LENGHT);
            builder.Property(s => s.cur_acc_year).IsRequired();
            builder.Property(s => s.backup_file).HasMaxLength(ConstantAccounting.MAX_LENGHT);
        }

    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Constant;
using Models.Entities;

namespace Infrastructure.Database.Configurations.Accounting
{
    public class AccServicesConfiguration : IEntityTypeConfiguration<AccService>
    {
        public void Configure(EntityTypeBuilder<AccService> builder)
        {
            builder.ToTable(ConstantAccounting.TABLE_NAME_ACCSERVICES_INFO, ConstantAccounting.SCHEMA_DB);
        }

    }
}

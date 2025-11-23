using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.G02.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.persistence.Data.Configurations
{
    public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.Property(o => o.ShortName).HasColumnType("varchar").HasMaxLength(128);
            builder.Property(o => o.Description).HasColumnType("varchar").HasMaxLength(256);
            builder.Property(o => o.DeliveryTime).HasColumnType("varchar").HasMaxLength(128);
            builder.Property(o => o.Price).HasColumnType("decimal(18,2)");
        }
    }
}

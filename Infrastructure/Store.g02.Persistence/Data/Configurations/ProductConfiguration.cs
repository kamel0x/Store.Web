using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Persistence.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {

        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p=>p.Brand).HasColumnType("varchar").HasMaxLength(250).IsRequired();
            builder.Property(p=>p.description).HasColumnType("varchar").HasMaxLength(550).IsRequired();
            builder.Property(p => p.name).HasColumnType("varchar").HasMaxLength(250).IsRequired();
            builder.Property(p=>p.price).HasColumnType("decimal").IsRequired();
            builder.HasKey(p => p.Id);
            builder.HasOne(p => p.Brand)
                .WithMany(p => p.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p=>p.Type)
                .WithMany(p=>p.Products)
                .HasForeignKey(p=>p.TypeId)
                .OnDelete(DeleteBehavior.NoAction);
                
        }
    }
}

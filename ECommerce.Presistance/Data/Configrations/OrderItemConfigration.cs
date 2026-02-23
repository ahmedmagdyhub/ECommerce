using ECommercee.Domain.Entity.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistance.Data.Configrations
{
    public class OrderItemConfigration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(x => x.Price).HasPrecision(8, 2);
            builder.OwnsOne(x => x.Product, OEntity =>
            {
                OEntity.Property(x => x.ProductName).HasMaxLength(50);
                OEntity.Property(x => x.PictureUrl).HasMaxLength(200);

            });
        }
    }
}

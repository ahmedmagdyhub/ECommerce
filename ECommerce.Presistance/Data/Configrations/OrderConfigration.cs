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
    public class OrderConfigration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.SubTotal).HasPrecision(8, 2);

            builder.OwnsOne(x => x.Address, OEntity =>
            {
                OEntity.Property(x => x.FirstName).HasMaxLength(50);
                OEntity.Property(x => x.LastName).HasMaxLength(50);
                OEntity.Property(x => x.City).HasMaxLength(50);
                OEntity.Property(x => x.Street).HasMaxLength(50);
                OEntity.Property(x => x.Country).HasMaxLength(50);
            });
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamEntityFramework.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(d => d.Order_Id);

            builder.HasMany(d => d.Ingridients)
                .WithOne(i => i.Dish)
                .HasPrincipalKey(d => d.Id)
                .HasForeignKey(i => i.DishId);

            builder.HasOne(d => d.Order)
                .WithMany(o => o.Dishes)
                .HasPrincipalKey(o => o.Id)
                .HasForeignKey(d => d.OrderId);
        }
    }
}

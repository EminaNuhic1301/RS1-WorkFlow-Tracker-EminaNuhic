using Market.Domain.Entities.Purchase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Purchase
{
    public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItemEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderItemEntity> builder)
        {
            builder.ToTable("PurchaseOrderItems");
            builder.Property(x => x.PurchasePrice)
                .HasPrecision(18, 2);

            builder.Property(x => x.LineAmount)
                .HasPrecision(18, 2);

            builder.HasOne(x => x.PurchaseOrder)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.PurchaseOrderId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .IsRequired().OnDelete(DeleteBehavior.Restrict);
        }
    }
}

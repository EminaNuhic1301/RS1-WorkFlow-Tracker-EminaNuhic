using Market.Domain.Entities.Purchase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Infrastructure.Database.Configurations.Purchase
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrderEntity>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderEntity> builder)
        {
            builder.ToTable("PurchaseOrders");

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(PurchaseOrderEntity.Constraints.CodeMaxLength);

            builder.Property(x => x.SupplierName)
                .IsRequired()
                .HasMaxLength(PurchaseOrderEntity.Constraints.SupplierNameMaxLength);

            builder.Property(x => x.Note)
                .HasMaxLength(PurchaseOrderEntity.Constraints.NoteMaxLength);

            builder.Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasFilter("[isDeleted]=0");

        }
    }
}

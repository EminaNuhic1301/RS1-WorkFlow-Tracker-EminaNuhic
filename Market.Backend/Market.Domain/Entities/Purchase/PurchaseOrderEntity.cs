using Market.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Purchase
{
    public class PurchaseOrderEntity:BaseEntity
    {

        public string Code { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
    public DateOnly ExpectedDate { get; set; }
        public string? Note { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsConfirmed { get; set; }
        public DateTime? ConfirmedAtUtc { get; set; }
        public ICollection<PurchaseOrderItemEntity> Items { get; set; } = new List<PurchaseOrderItemEntity>();

        public static class Constraints
        {
            public const int CodeMaxLength = 20;
            public const int SupplierNameMaxLength = 80;
            public const int NoteMaxLength = 200;
        }
    }
}

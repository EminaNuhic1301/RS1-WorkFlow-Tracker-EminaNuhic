using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Domain.Entities.Purchase
{
    public class PurchaseOrderItemEntity:BaseEntity
    {
        public int PurchaseOrderId { get; set; }
        public PurchaseOrderEntity PurchaseOrder { get; set; }
        public int ProductId { get; set; }
        public ProductEntity Product { get; set; } = null;
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal LineAmount { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Commands.Create
{
    public class CreatePurchaseOrderCommand:IRequest<int>
    {
        public string Code { get; set; }
        public string SupplierName { get; set; } = string.Empty;

        public DateOnly ExpectedDate { get; set; }
        public string? Note { get; set; }

        public List<CreatePurchaseOrderCommandItem> Items { get; set; } = [];

    }

    public class CreatePurchaseOrderCommandItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
    }
}

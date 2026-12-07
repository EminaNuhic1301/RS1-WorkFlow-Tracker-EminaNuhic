using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Queries.List
{
    public class ListPurchaseOrderQueryDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateOnly ExpectedDate { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsConfirmed { get; set; }

    }

   
}

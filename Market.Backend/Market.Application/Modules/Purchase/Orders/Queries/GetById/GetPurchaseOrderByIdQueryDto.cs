using Market.Domain.Entities.Purchase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Queries.GetById
{
    public class GetPurchaseOrderByIdQueryDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateOnly ExpectedDate { get; set; }
        public string? Note { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsConfirmed { get; set; }
        public DateTime? ConfirmedAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public List<GetPurchaseOrderByIdQueryItemDto> Items { get; set; } = []; 

    }

    public class GetPurchaseOrderByIdQueryItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal LineAmount { get; set; }
    }
}

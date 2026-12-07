using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Queries.List
{
    public class ListPurchaseOrderQuery:BasePagedQuery<ListPurchaseOrderQueryDto>
    {
        public string? Search { get; set; }
        public bool? IsConfirmed { get; set; }
    }
}

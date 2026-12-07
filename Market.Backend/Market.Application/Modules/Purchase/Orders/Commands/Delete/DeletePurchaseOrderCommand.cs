using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Commands.Delete
{
    public class DeletePurchaseOrderCommand:IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}

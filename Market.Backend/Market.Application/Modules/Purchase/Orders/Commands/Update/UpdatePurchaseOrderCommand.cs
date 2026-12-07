using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Commands.Update
{
    public class UpdatePurchaseOrderCommand:IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}

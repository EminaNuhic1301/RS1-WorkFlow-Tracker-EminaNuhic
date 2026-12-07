using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Queries.GetById
{
    public class GetPurchaseOrderByIdQuery:IRequest<GetPurchaseOrderByIdQueryDto>
    {
        public required int Id { get; set; }
    }
}

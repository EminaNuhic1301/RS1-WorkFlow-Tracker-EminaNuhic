using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Queries.List
{
    public class ListPurchaseOrderQueryHandler(IAppDbContext context)
  : IRequestHandler<ListPurchaseOrderQuery, PageResult<ListPurchaseOrderQueryDto>>
    {
        public async Task<PageResult<ListPurchaseOrderQueryDto>> Handle(ListPurchaseOrderQuery request, CancellationToken cancellationToken)
        {
            var query = context.PurchaseOrders.AsNoTracking().Where(x => !x.IsDeleted);

            var search = request.Search?.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToLower();
                query = query.Where(x =>
                x.Code.ToLower().Contains(s) ||
                x.SupplierName.ToLower().Contains(s)
                );
            }

            if (request.IsConfirmed.HasValue)
            {
                query = query.Where(x => x.IsConfirmed == request.IsConfirmed.Value);
            }
            var projected = query
                .OrderBy(x => x.ExpectedDate)
                .ThenBy(x => x.Id)
                .Select(x => new ListPurchaseOrderQueryDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    SupplierName = x.SupplierName,
                    ExpectedDate = x.ExpectedDate,
                    ItemsCount = x.ItemsCount,
                    TotalAmount = x.TotalAmount,
                    IsConfirmed = x.IsConfirmed

                });

            return await PageResult<ListPurchaseOrderQueryDto>
        .FromQueryableAsync(projected, request.Paging, cancellationToken);

        }
    }
}

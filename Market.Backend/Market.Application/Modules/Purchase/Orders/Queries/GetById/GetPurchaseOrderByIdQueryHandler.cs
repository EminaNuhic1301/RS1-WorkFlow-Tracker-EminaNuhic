using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Queries.GetById
{
    public class GetPurchaseOrderByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetPurchaseOrderByIdQuery, GetPurchaseOrderByIdQueryDto>
    {
        public async Task<GetPurchaseOrderByIdQueryDto> Handle(GetPurchaseOrderByIdQuery request, CancellationToken cancellationToken)
        {

            var order = await context.PurchaseOrders
                .AsNoTracking()
                .Where(x => x.Id == request.Id && !x.IsDeleted).Select(x => new GetPurchaseOrderByIdQueryDto
                {
                    Id=x.Id,
                    Code = x.Code,
                    SupplierName = x.SupplierName,
                    ExpectedDate = x.ExpectedDate,
                    Note = x.Note,
                    ItemsCount = x.ItemsCount,
                    TotalAmount = x.TotalAmount,
                    IsConfirmed = x.IsConfirmed,
                    ConfirmedAtUtc = x.ConfirmedAtUtc,
                    CreatedAtUtc = x.CreatedAtUtc,
                    Items = x.Items
                    .OrderBy(i => i.Id).Select(i => new GetPurchaseOrderByIdQueryItemDto
                    {
                        Id=x.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        ProductPrice = i.Product.Price,
                        Quantity = i.Quantity,
                        PurchasePrice = i.PurchasePrice,
                        LineAmount = i.LineAmount
                    }).ToList()
                }).FirstOrDefaultAsync(cancellationToken);

            if (order is null)
            {
                throw new MarketNotFoundException("Nabavka nije pronadjena");
            }

            return order;
        }
    }
}

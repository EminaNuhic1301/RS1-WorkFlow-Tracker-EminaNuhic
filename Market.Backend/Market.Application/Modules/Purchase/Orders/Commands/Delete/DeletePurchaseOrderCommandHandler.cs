using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Commands.Delete
{
    public class DeletePurchaseOrderCommandHandler(IAppDbContext context, IAppCurrentUser user) : IRequestHandler<DeletePurchaseOrderCommand, Unit>
    {
        public async Task<Unit> Handle(DeletePurchaseOrderCommand request, CancellationToken cancellationToken)
        {

            var order = await context.PurchaseOrders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if(order is null)
            {
                throw new MarketNotFoundException("Narudzba nije pronadjena");
            }

            if (order.IsConfirmed)
            {
                throw new MarketConflictException("Potvrdjena narudzba se ne moze obrisati");
            }

            order.IsDeleted = true;
            foreach (var item in order.Items)
                item.IsDeleted = true;

            await context.SaveChangesAsync(cancellationToken);
            return Unit.Value;

        }
    }
}

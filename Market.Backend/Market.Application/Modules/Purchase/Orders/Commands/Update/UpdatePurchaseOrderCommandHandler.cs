using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Commands.Update
{
    public class UpdatePurchaseOrderCommandHandler(IAppDbContext context) : IRequestHandler<UpdatePurchaseOrderCommand, Unit>
    {
        public async Task<Unit> Handle(UpdatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await context.PurchaseOrders.FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, cancellationToken);


            if (order is null)
            {
                throw new MarketNotFoundException("Narudzba nije pronadjena");
            }

            if (order.IsConfirmed)
            {
                throw new MarketConflictException("Narudzba je vec potvrdjena");
            }

            order.IsConfirmed = true;
            order.ConfirmedAtUtc = DateTime.UtcNow;

            await context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}

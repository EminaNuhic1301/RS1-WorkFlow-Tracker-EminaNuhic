using Market.Domain.Entities.Purchase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Market.Application.Modules.Purchase.Orders.Commands.Create
{
    public class CreatePurchaseOrderCommandHandler(IAppDbContext ctx) : IRequestHandler<CreatePurchaseOrderCommand, int>
    {
        public async Task<int> Handle(CreatePurchaseOrderCommand request, CancellationToken cancellationToken)
        {

            var code = request.Code.Trim();
            var supplierName = request.SupplierName.Trim();
            var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

            bool codeExists = await ctx.PurchaseOrders
                .AnyAsync(p => p.Code == code && !p.IsDeleted, cancellationToken);

            if (codeExists)
            {
                throw new MarketConflictException("Nabavka sa ovim kodom vec postoji");
            }

            List<int> productIds = request.Items.Select(i => i.ProductId).ToList();

            Dictionary<int, ProductEntity> productsMap = await ctx.Products
                .Where(p => productIds.Contains(p.Id))
                .AsNoTracking()
                .ToDictionaryAsync(p => p.Id, cancellationToken);


            #region Create order and items
            var order = new PurchaseOrderEntity
            {
                Code = code,
                SupplierName = supplierName,
                ExpectedDate = request.ExpectedDate,
                Note = note,
                IsConfirmed = false,
                ConfirmedAtUtc = null, //posto moze bit null onda stavljam ? kod njega u domain - u
                TotalAmount = 0m
            };

            foreach (var item in request.Items)
            {
                ProductEntity? product = productsMap.GetValueOrDefault(item.ProductId);

                if (product is null)
                {
                    throw new MarketNotFoundException($"Proizvod (ID={item.ProductId}) nije pronađen.");
                }

                // Nabavna cijena ne smije biti veća od prodajne (409).
                if (item.PurchasePrice > product.Price)
                {
                    throw new MarketConflictException(
                        $"Nabavna cijena za proizvod {product.Name} ({item.PurchasePrice}) ne smije biti veća od prodajne cijene ({product.Price}).");
                }

                decimal lineAmount = RoundMoney(item.PurchasePrice * item.Quantity);

                order.Items.Add(new PurchaseOrderItemEntity
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PurchasePrice = item.PurchasePrice,
                    LineAmount = lineAmount
                });

                order.TotalAmount += lineAmount;
            }

            order.ItemsCount = order.Items.Count;
            #endregion

            ctx.PurchaseOrders.Add(order);
            await ctx.SaveChangesAsync(cancellationToken);

            return order.Id;

        }
        private static decimal RoundMoney(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
      
    }

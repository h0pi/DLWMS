using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Create
{
    public class CreateProductReservationsCommandHandler(
    IAppDbContext ctx) : IRequestHandler<CreateProductReservationsCommand, int>
    {
        public async Task<int> Handle(CreateProductReservationsCommand request, CancellationToken ct)
        {
            var normalized = request.Code?.Trim();

            var product = await ctx.Products
                .Where(x => x.Id == request.ProductId)
                .FirstOrDefaultAsync(ct);

            if (product is null)
            {
                throw new MarketNotFoundException("Product does not exist", request.ProductId);
            }



            if (string.IsNullOrWhiteSpace(normalized))
                throw new ValidationException("Code is required.");

            // Check if a product with the same name already exists.
            bool exists = await ctx.ProductReservations
                .AnyAsync(x => !x.IsDeleted && x.Code.Trim().ToLower() == normalized.ToLower(), ct);

            if (exists)
            {
                throw new MarketConflictException("Code already exists.");
            }

            int active = await ctx.ProductReservations.Where(x=>!x.IsCancelled&&request.ProductId == x.ProductId &&x.ReservedUntilUtc>=DateTime.UtcNow.Date).SumAsync(x=>x.Quantity, ct);

            int sum = active + request.Quantity;
            if (sum > product.StockQuantity) { throw new MarketConflictException("There is not enough in stock."); }


            var productReservation = new ProductReservationEntity
            {
                Code = request.Code,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                ReservedUntilUtc = request.ReservedUntilUtc,
                IsCancelled = false
            };

            ctx.ProductReservations.Add(productReservation);
            await ctx.SaveChangesAsync(ct);

            // Invalidate catalog cache

            return productReservation.Id;
        }
    }

}

using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Update
{
    public sealed class UpdateProductReservationsCommandHandler(
    IAppDbContext ctx) : IRequestHandler<UpdateProductReservationsCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateProductReservationsCommand request, CancellationToken ct)
        {
            var normalized = request.Code?.Trim();

            var entity = await ctx.ProductReservations.FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (entity is null)
                throw new MarketNotFoundException("Reservation not found.");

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
                .AnyAsync(x => x.Id!=request.Id && !x.IsDeleted && x.Code.Trim().ToLower() == normalized.ToLower(), ct);

            if (exists)
            {
                throw new MarketConflictException("Code already exists.");
            }

            if (!request.IsCancelled)
            {
                int active = await ctx.ProductReservations.Where(x => x.Id!=request.Id&& !x.IsCancelled && request.ProductId == x.ProductId && x.ReservedUntilUtc >= DateTime.UtcNow.Date).SumAsync(x => x.Quantity, ct);

                int sum = active + request.Quantity;
                if (sum > product.StockQuantity) { throw new MarketConflictException("There is not enough in stock."); }
            }
            

            entity.Code = normalized;
            entity.ProductId = request.ProductId;
            entity.Quantity = request.Quantity;
            entity.ReservedUntilUtc = request.ReservedUntilUtc;
            entity.IsCancelled = request.IsCancelled;

            await ctx.SaveChangesAsync(ct);

            // Invalidate catalog cache

            return Unit.Value;
        }
    }

}

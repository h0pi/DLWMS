using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Commands.Update
{
    public sealed class UpdateProductSuppliesCommandHandler(
      IAppDbContext ctx) : IRequestHandler<UpdateProductSuppliesCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateProductSuppliesCommand request, CancellationToken ct)
        {
            var entity = await ctx.ProductSupplies
           .Where(x => x.Id == request.id)
           .FirstOrDefaultAsync(ct);

            if (entity is null)
                throw new MarketNotFoundException($"Product (ID={request.id}) nije pronađena.");

            var normalized = request.code?.Trim();

            var product = await ctx.Products.FirstOrDefaultAsync(x => x.Id == request.productId, ct);
            if (product == null) { throw new ValidationException("This Product does not exists."); }

            if (string.IsNullOrWhiteSpace(normalized))
                throw new ValidationException("Name is required.");

            bool exists = await ctx.ProductSupplies
                .AnyAsync(x =>x.Id!=request.id && x.Code.Trim().ToLower() == normalized.ToLower(), ct);

            if (exists)
            {
                throw new MarketConflictException("Code already exists.");
            }

            if (!request.isReceived)
            {
                int countOpen = await ctx.ProductSupplies.Where(x => x.Id != request.id && x.ProductId == request.productId && !x.IsReceived).CountAsync();

                if (countOpen >= 3) { throw new MarketConflictException("There is already 3 open for this product."); }
            }


            if (request.unitCost >= product.Price) { throw new MarketConflictException("Unit cost has to be lower than product price."); }

            entity.Code =normalized;
            entity.ProductId = request.productId;
            entity.UnitCost = request.unitCost;
            entity.Quantity = request.quantity;
            entity.ExpectedAtUtc = request.excpectedAtUtc;
            entity.IsReceived = request.isReceived;
            
     

            await ctx.SaveChangesAsync(ct);

            // Invalidate catalog cache

            return Unit.Value;
        }
    }
}

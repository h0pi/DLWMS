using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Commands.Create
{
    public class CreateProductSuppliesCommandHandler(
    IAppDbContext ctx) : IRequestHandler<CreateProductSuppliesCommand, int>
    {
        public async Task<int> Handle(CreateProductSuppliesCommand request, CancellationToken ct)
        {
            var normalized = request.code?.Trim();

            var product = await ctx.Products.FirstOrDefaultAsync(x => x.Id == request.productId, ct);
            if(product == null) { throw new ValidationException("This Product does not exists."); }

            if (string.IsNullOrWhiteSpace(normalized))
                throw new ValidationException("Name is required.");

            // Check if a product with the same name already exists.
            bool exists = await ctx.ProductSupplies
                .AnyAsync(x => x.Code.Trim().ToLower() == normalized.ToLower(), ct);

            if (exists)
            {
                throw new MarketConflictException("Code already exists.");
            }

            int countOpen = await ctx.ProductSupplies.Where(x => x.ProductId == request.productId && !x.IsReceived).CountAsync();

            if (countOpen >= 3) { throw new MarketConflictException("There is already 3 open for this product."); }

            if(request.unitCost >= product.Price) { throw new MarketConflictException("Unit cost has to be lower than product price."); }

            var productSupply = new ProductSupplyEntity
            {
                Code = request.code,
                ProductId = request.productId,
                UnitCost = request.unitCost,
                Quantity = request.quantity,
                ExpectedAtUtc = request.excpectedAtUtc,
                IsReceived = false
            };

            ctx.ProductSupplies.Add(productSupply);
            await ctx.SaveChangesAsync(ct);

            return productSupply.Id;
        }
    }
}

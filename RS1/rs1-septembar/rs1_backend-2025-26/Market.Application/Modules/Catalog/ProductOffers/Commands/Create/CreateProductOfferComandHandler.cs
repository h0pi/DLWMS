using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.ProductCategories.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Commands.Create
{
    public class CreateProductOfferCommandHandler(
    IAppDbContext context,
    ICatalogCacheVersionService cacheVersionService) : IRequestHandler<CreateProductOfferCommand, int>
    {
        public async Task<int> Handle(CreateProductOfferCommand request, CancellationToken cancellationToken)
        {
            var normalized = request.Code?.Trim();

            if (string.IsNullOrWhiteSpace(normalized))
                throw new ValidationException("Code is required.");

            // Check if a category with the same name already exists.
            bool exists = await context.ProductOffers
                .AnyAsync(x => x.Code.ToLower() == normalized.ToLower(), cancellationToken);

            if (exists)
            {
                throw new MarketConflictException("Code already exists.");
            }

            bool productExists = await context.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken);
            if (!productExists)
                throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

            bool productOfferExists = await context.ProductOffers
                .AnyAsync(x => x.ProductId == request.ProductId && x.IsEnabled==true && x.ValidUntilUtc.Date >= DateTime.UtcNow.Date, cancellationToken);

            if (productOfferExists)
            {
                throw new MarketConflictException("Active offer for this product already exists already exists.");
            }

            var category = new ProductOfferEntity
            {
                Code = normalized,
                ProductId = request.ProductId,
                IsEnabled = true,
                ValidUntilUtc = request.ValidUntilUtc,
                DiscountPercent = request.DiscountPercent,
            };

            context.ProductOffers.Add(category);
            await context.SaveChangesAsync(cancellationToken);

            // Invalidate catalog cache
            await cacheVersionService.BumpVersionAsync(cancellationToken);

            return category.Id;
        }
    }

}

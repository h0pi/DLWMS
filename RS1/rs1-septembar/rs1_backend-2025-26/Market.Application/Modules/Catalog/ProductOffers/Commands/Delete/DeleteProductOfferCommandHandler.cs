using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.ProductCategories.Commands.Delete;
using Market.Application.Modules.Catalog.Products.Commands.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Commands.Delete
{
    public class DeleteProductOfferCommandHandler(
     IAppDbContext context,
     IAppCurrentUser appCurrentUser,
     ICatalogCacheVersionService cacheVersionService) : IRequestHandler<DeleteProductOfferCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteProductOfferCommand request, CancellationToken cancellationToken)
        {
            if (!appCurrentUser.IsAdmin)
                throw new MarketBusinessRuleException("123", "Samo admin moze brisati.");

            var product = await context.ProductOffers
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (product is null)
                throw new MarketNotFoundException("Offer nije pronađena.");

            if (product.IsEnabled)
                throw new MarketBusinessRuleException("123", "Offer je aktivan, iskljucite offer prije brisanja.");

            context.ProductOffers.Remove(product);
            await context.SaveChangesAsync(cancellationToken);

            // Invalidate catalog cache
            await cacheVersionService.BumpVersionAsync(cancellationToken);

            return Unit.Value;
        }
    }

}

using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Commands.Update
{
    public sealed class UpdateProductOfferCommandHandler(
     IAppDbContext ctx,
     ICatalogCacheVersionService cacheVersionService) : IRequestHandler<UpdateProductOfferCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateProductOfferCommand request, CancellationToken ct)
        {
            var normalized = request.Code?.Trim();

            var entity = await ctx.ProductOffers
                .Where(x => x.Id == request.Id)
                .FirstOrDefaultAsync(ct);

            if (entity is null)
                throw new MarketNotFoundException($"Offer (ID={request.Id}) nije pronađena.");

            bool productExists = await ctx.Products.AnyAsync(x => x.Id == request.ProductId, ct);
            if (!productExists)
                throw new MarketNotFoundException($"Proizvod (ID={request.ProductId}) nije pronađen.");

            // Check for duplicate name (case-insensitive, except for the same ID)
            var codeExists = await ctx.ProductOffers
                .AnyAsync(x => x.Id != request.Id && x.Code.ToLower() == request.Code.ToLower(), ct);

            if (codeExists)
            {
                throw new MarketConflictException("Code already exists.");
            }


            if (request.IsEnabled)
            {
                bool hasOtherActive = await ctx.ProductOffers
                    .AnyAsync(x => x.Id != request.Id
                                && x.ProductId == request.ProductId
                                && x.IsEnabled
                                && x.ValidUntilUtc.Date >= DateTime.UtcNow.Date, ct);

                if (hasOtherActive)
                    throw new MarketConflictException("Proizvod već ima aktivnu promotivnu ponudu.");
            }


            entity.Code = request.Code.Trim();
            entity.ProductId = request.ProductId;
            entity.DiscountPercent = request.DiscountPercent;
            entity.ValidUntilUtc = request.ValidUntilUtc;
            entity.IsEnabled = request.IsEnabled;

            await ctx.SaveChangesAsync(ct);

            // Invalidate catalog cache
            await cacheVersionService.BumpVersionAsync(ct);

            return Unit.Value;
        }
    }

}

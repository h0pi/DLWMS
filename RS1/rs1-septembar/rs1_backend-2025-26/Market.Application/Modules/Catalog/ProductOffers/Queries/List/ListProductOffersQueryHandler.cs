using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Queries.List
{
    public sealed class ListProductOffersQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListProductOffersQuery, PageResult<ListProductOffersQueryDto>>
    {
        public async Task<PageResult<ListProductOffersQueryDto>> Handle(
            ListProductOffersQuery request, CancellationToken ct)
        {
            var q = ctx.ProductOffers.AsNoTracking();

            if (request.ProductId != null)
            {
                q = q.Where(x => x.ProductId == request.ProductId);
            }

            if (request.OnlyActive == true)
                q = q.Where(x => x.IsEnabled && x.ValidUntilUtc.Date >= DateTime.UtcNow.Date);

            var projectedQuery = q.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id)
                .Select(x => new ListProductOffersQueryDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    ProductName = x.Product!.Name,
                    Price = x.Product!.Price,
                    DiscountPercent = x.DiscountPercent,
                    ValidUntilUtc = x.ValidUntilUtc,
                    IsEnabled = x.IsEnabled,
                    StateType = !x.IsEnabled
                        ? ProductOfferStateType.Iskljucena
                        : x.ValidUntilUtc.Date < DateTime.UtcNow.Date
                            ? ProductOfferStateType.Istekla
                            : ProductOfferStateType.Aktivna
                });

            var res = await PageResult<ListProductOffersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);

            foreach (var item in res.Items)
            {
                item.DisqountedPrice = Math.Round(item.Price * (1 - item.DiscountPercent / 100m), 2, MidpointRounding.AwayFromZero);
            }
            return res;
        }
    }
}

using Market.Application.Modules.Catalog.ProductCategories.Queries.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Queries.GetById
{
    public class GetProductOfferByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetProductOfferByIdQuery, GetProductOfferByIdQueryDto>
    {
        public async Task<GetProductOfferByIdQueryDto> Handle(GetProductOfferByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await context.ProductOffers
                .Where(c => c.Id == request.Id)
                .Select(x => new GetProductOfferByIdQueryDto
                {
                    Code = x.Code,
                    ProductId = x.ProductId,
                    DiscountPercent = x.DiscountPercent,
                    ValidUntilUtc = x.ValidUntilUtc,
                    IsEnabled   = x.IsEnabled,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (category == null)
            {
                throw new MarketNotFoundException($"Product offer with Id {request.Id} not found.");
            }

            return category;
        }
    }
}

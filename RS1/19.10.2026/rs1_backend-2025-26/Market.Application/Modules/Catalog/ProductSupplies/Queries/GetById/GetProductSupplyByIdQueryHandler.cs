using Market.Application.Modules.Catalog.Products.Queries.GetById;
using Market.Application.Modules.Catalog.ProductSupplies.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Queries.GetById
{
    public class GetProductSupplyByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetProductSupplyByIdQuery, GetProductSupplyByIdQueryDto>
    {
        public async Task<GetProductSupplyByIdQueryDto> Handle(GetProductSupplyByIdQuery request, CancellationToken cancellationToken)
        {
            var q = context.ProductSupplies.Where(c=>c.Id == request.Id);

            var projectedQuery = await q
                .Select(x => new GetProductSupplyByIdQueryDto
                {
                    id = x.Id,
                    code = x.Code,
                    productId = x.ProductId,
                    productName = x.Product.Name,
                    unitCost = x.UnitCost,
                    quantity = x.Quantity,
                    excpectedAtUtc = x.ExpectedAtUtc,
                    isReceived = x.IsReceived,
                }).FirstOrDefaultAsync();

            if (projectedQuery == null)
            {
                throw new MarketNotFoundException($"Product with Id {request.Id} not found.");
            }


            return projectedQuery;
        }
    }
}

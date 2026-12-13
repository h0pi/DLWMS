using Market.Application.Modules.Catalog.Products.Queries.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Queries.GetById
{
    public class GetProductReservationByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetProductReservationByIdQuery, GetProductReservationByIdQueryDto>
    {
        public async Task<GetProductReservationByIdQueryDto> Handle(GetProductReservationByIdQuery request, CancellationToken cancellationToken)
        {
            var q = context.ProductReservations
                .Where(c => c.Id == request.Id);

            var dto = await q
                .Select(x => new GetProductReservationByIdQueryDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    Quantity = x.Quantity,
                    ReservedUntilUtc = x.ReservedUntilUtc,
                    IsCancelled = x.IsCancelled,
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (dto == null)
            {
                throw new MarketNotFoundException($"Product with Id {request.Id} not found.");
            }

            return dto;
        }
    }
}

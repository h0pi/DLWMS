using Market.Application.Modules.Catalog.Products.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Queries.List
{
    public sealed class ListProductReservationsQueryHandler(IAppDbContext ctx)
         : IRequestHandler<ListProductReservationsQuery, PageResult<ListProductReservationsQueryDto>>
    {
        public async Task<PageResult<ListProductReservationsQueryDto>> Handle(
            ListProductReservationsQuery request, CancellationToken ct)
        {
            var q = ctx.ProductReservations.AsNoTracking();


            if (request.productId != null)
            {
                q = q.Where(x => x.ProductId == request.productId);
            }


            if (request.onlyActive == true)
            {
                q = q.Where(x => !x.IsCancelled && x.ReservedUntilUtc >= DateTime.UtcNow.Date);
            }

            var projectedQuery = q.OrderByDescending(x => x.CreatedAtUtc).ThenByDescending(x => x.Id)
                .Select(x => new ListProductReservationsQueryDto
                {
                    Id = x.Id,
                    Code = x.Code,
                    ProductName = x.Product.Name,
                    ProductPrice = x.Product.Price,
                    Quantity = x.Quantity,
                    ReservationValue = ProductReservationRules.GetReservationValue(x.Product.Price, x.Quantity),
                    ReservedUntilUtc = x.ReservedUntilUtc,
                    IsCancelled = x.IsCancelled,
                    State = ProductReservationRules.GetState(x.IsCancelled, x.ReservedUntilUtc, DateTime.UtcNow.Date)
                });

            return await PageResult<ListProductReservationsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}

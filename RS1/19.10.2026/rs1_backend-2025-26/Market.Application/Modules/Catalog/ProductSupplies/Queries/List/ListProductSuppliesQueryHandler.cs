namespace Market.Application.Modules.Catalog.ProductSupplies.Queries.List;

public sealed class ListProductSuppliesQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListProductSuppliesQuery, PageResult<ListProductSuppliesQueryDto>>
{
    public async Task<PageResult<ListProductSuppliesQueryDto>> Handle(
        ListProductSuppliesQuery request, CancellationToken ct)
    {
        var q = ctx.ProductSupplies.AsNoTracking();

        if (request.productId != null) { 
            q = q.Where(x=>x.ProductId == request.productId);
        }

        if (request.onlyLate==true)
        {
            q = q.Where(x => !x.IsReceived && x.ExpectedAtUtc < DateTime.UtcNow.Date);
        }

       

        var projectedQuery = q.OrderByDescending(x => x.ExpectedAtUtc).ThenByDescending(x=>x.Id)
            .Select(x => new ListProductSuppliesQueryDto
            {
                id= x.Id,
                code= x.Code,
                productId= x.ProductId,
                productName=x.Product.Name,
                unitCost= x.UnitCost,
                quantity= x.Quantity,
                supplyValue= ProductSupplyRules.GetSupplyValue(x.UnitCost, x.Quantity),
                excpectedAtUtc = x.ExpectedAtUtc,
                isReceived= x.IsReceived,
                state= ProductSupplyRules.GetState(x.IsReceived, x.ExpectedAtUtc, DateTime.UtcNow.Date),
            });

        return await PageResult<ListProductSuppliesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }


}

namespace Market.Application.Modules.Catalog.ProductBundles.Queries.List;

public sealed class ListProductBundlesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListProductBundlesQuery, PageResult<ListProductBundlesQueryDto>>
{
    public async Task<PageResult<ListProductBundlesQueryDto>> Handle(
        ListProductBundlesQuery request,
        CancellationToken ct)
    {
        var query = ctx.ProductBundles.AsNoTracking();

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip(request.Paging.SkipCount)
            .Take(request.Paging.PageSize)
            .Select(x => new ListProductBundlesQueryDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                DiscountPercent = x.DiscountPercent,
                ItemsCount = x.ItemsCount,
                TotalAmount = x.TotalAmount,
                BundlePrice = x.BundlePrice,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);

        return new PageResult<ListProductBundlesQueryDto>
        {
            Items = items,
            PageSize = request.Paging.PageSize,
            CurrentPage = request.Paging.Page,
            IncludedTotal = true,
            TotalItems = total,
            TotalPages = (int)Math.Ceiling(total / (double)request.Paging.PageSize)
        };
    }
}

namespace Market.Application.Modules.Catalog.ProductBundles.Queries.List;

public sealed class ListProductBundlesQueryDto
{
    public required int Id { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required int DiscountPercent { get; init; }
    public required int ItemsCount { get; init; }
    public required decimal TotalAmount { get; init; }
    public required decimal BundlePrice { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}

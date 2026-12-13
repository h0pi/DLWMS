namespace Market.Application.Modules.Catalog.ProductSupplies.Queries.List;

public sealed class ListProductSuppliesQuery : BasePagedQuery<ListProductSuppliesQueryDto>
{
    public int? productId { get; set; } 
    public bool? onlyLate { get; set; } = false;
}


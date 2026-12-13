namespace Market.Application.Modules.Catalog.ProductSupplies.Queries.List;

public sealed class ListProductSuppliesQueryDto
{
    public required int id { get; init; }
    
    public required string code { get; set; }
    public int productId { get; set; }
    public string productName { get; set; }
    public decimal unitCost { get; set; }
    public int quantity { get; set; }
    public decimal supplyValue { get; set; }
    public DateTime excpectedAtUtc { get; set; }
    public bool isReceived { get; set; }
    public SupplyStateType state { get; set; }

}

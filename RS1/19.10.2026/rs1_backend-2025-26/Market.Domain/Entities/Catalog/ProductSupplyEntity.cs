using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

public class ProductSupplyEntity : BaseEntity
{
    public required string Code { get; set; }

    public int ProductId { get; set; }

    public ProductEntity? Product { get; set; }

    public int Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public DateTime ExpectedAtUtc { get; set; }

    public bool IsReceived { get; set; }

    public static class Constraints
    {
        public const int CodeMaxLength = 20;
        public const int QuantityMin = 1;
        public const int QuantityMax = 1000;
    }
}

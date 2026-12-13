using Market.Domain.Common;
using Market.Domain.Entities.Sales;

namespace Market.Domain.Entities.Catalog;

public class ProductBundleEntity : BaseEntity
{
    public required string Code { get; set; }

    public required string Name { get; set; }

    public int DiscountPercent { get; set; }

    public int ItemsCount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal BundlePrice { get; set; }
    public IReadOnlyCollection<ProductBundleItemEntity> Items { get; set; } = new List<ProductBundleItemEntity>();

    public static class Constraints
    {
        public const int CodeMaxLength = 20;
        public const int NameMaxLength = 200;
        public const int DiscountPercentMin = 0;
        public const int DiscountPercentMax = 50;
        public const int QuantityMin = 1;
        public const int QuantityMax = 100;
        public const int ItemsMin = 2;
    }
}

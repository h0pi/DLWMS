namespace Market.Infrastructure.Database.Configurations.Catelog;

public sealed class ProductBundleConfiguration : IEntityTypeConfiguration<ProductBundleEntity>
{
    public void Configure(EntityTypeBuilder<ProductBundleEntity> builder)
    {
        builder.ToTable("ProductBundles");

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(ProductBundleEntity.Constraints.CodeMaxLength);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(ProductBundleEntity.Constraints.NameMaxLength);

        builder.Property(x => x.DiscountPercent).IsRequired();
        builder.Property(x => x.ItemsCount).IsRequired();
        builder.Property(x => x.TotalAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.BundlePrice).HasPrecision(18, 2).IsRequired();
    }
}

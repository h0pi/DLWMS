namespace Market.Infrastructure.Database.Configurations.Catelog;

public sealed class ProductSupplyConfiguration : IEntityTypeConfiguration<ProductSupplyEntity>
{
    public void Configure(EntityTypeBuilder<ProductSupplyEntity> builder)
    {
        builder.ToTable("ProductSupplies");

        builder
            .Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(ProductSupplyEntity.Constraints.CodeMaxLength);

        builder
            .Property(x => x.Quantity)
            .IsRequired();

        builder
            .Property(x => x.UnitCost)
            .HasPrecision(18, 2)
            .IsRequired();

        builder
            .Property(x => x.ExpectedAtUtc)
            .IsRequired();

        builder
            .Property(x => x.IsReceived)
            .IsRequired();

        builder
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

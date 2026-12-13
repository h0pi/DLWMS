using Market.Domain.Entities.Sales;

namespace Market.Infrastructure.Database.Configurations.Sales;

public class ProformaItemConfiguration : IEntityTypeConfiguration<ProformaItemEntity>
{
    public void Configure(EntityTypeBuilder<ProformaItemEntity> builder)
    {
        builder
            .ToTable("ProformaItems");

        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Property(x => x.LineAmount).HasPrecision(18, 2);

        builder
          .HasOne(x => x.Product)
          .WithMany() // ako nemamo navigaciju, onda stavimo samo WithMany()
          .HasForeignKey(x => x.ProductId)
          .OnDelete(DeleteBehavior.Restrict);// Restrict — do not allow deleting a Product if it has OrderItems


        builder
            .HasOne(x => x.Proforma)
            .WithMany(x => x.Item) // ako nemamo navigaciju, onda stavimo samo WithMany()
            .HasForeignKey(x => x.ProformaId)
            .OnDelete(DeleteBehavior.Cascade);// Cascade — deleting a Order will delete OrderItems
    }
}
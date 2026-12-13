using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Infrastructure.Database.Configurations.Catalog
{
    public sealed class ProductBundleItemConfiguration : IEntityTypeConfiguration<ProductBundleItemEntity>
    {
        public void Configure(EntityTypeBuilder<ProductBundleItemEntity> builder)
        {
            builder
           .ToTable("ProductBundleItems");

            builder
              .HasOne(x => x.Product)
              .WithMany() // ako nemamo navigaciju, onda stavimo samo WithMany()
              .HasForeignKey(x => x.ProductId)
              .OnDelete(DeleteBehavior.Restrict);// Restrict — do not allow deleting a Product if it has OrderItems


            builder
                .HasOne(x => x.ProductBundle)
                .WithMany(x => x.Items) // ako nemamo navigaciju, onda stavimo samo WithMany()
                .HasForeignKey(x => x.ProductBundleId)
                .OnDelete(DeleteBehavior.Cascade);// Cascade — 
        }
    }
}

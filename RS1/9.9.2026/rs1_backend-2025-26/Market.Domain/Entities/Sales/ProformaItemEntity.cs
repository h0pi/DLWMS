using Market.Domain.Common;
using Market.Domain.Entities.Catalog;

namespace Market.Domain.Entities.Sales;

public class ProformaItemEntity : BaseEntity
{
    public int ProformaId { get; set; }
    public ProformaEntity? Proforma{ get; set; }
    public int ProductId { get; set; }
    public ProductEntity? Product { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineAmount{ get; set; }
}

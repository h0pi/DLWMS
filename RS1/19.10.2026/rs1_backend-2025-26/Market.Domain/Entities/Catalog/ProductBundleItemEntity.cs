using Market.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Domain.Entities.Catalog
{
    public class ProductBundleItemEntity : BaseEntity
    {
        public int ProductBundleId { get; set; }
        public ProductBundleEntity? ProductBundle { get; set; }
        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineAmount { get; set; }

        //        ProductBundleId FK na roditelja
        //ProductId FK na proizvod
        //Quantity int, količina
        //UnitPrice decimal (18,2), cijena proizvoda pročitana na backendu
        //LineAmount decimal (18,2), iznos stavke
        //BaseEntity polja uobičajeno nasljeđivanje kao u start

    }
}

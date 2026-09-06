using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Queries.List
{
    public class ListProductOffersQueryDto
    {
        public int Id { get; set; }
        public  string Code { get; set; }
        public string ProductName { get; set; } = "";
        public decimal Price{ get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DisqountedPrice{ get; set; }
        public DateTime ValidUntilUtc { get; set; }
        public bool IsEnabled { get; set; }
        public ProductOfferStateType StateType { get; set; }
    }
}

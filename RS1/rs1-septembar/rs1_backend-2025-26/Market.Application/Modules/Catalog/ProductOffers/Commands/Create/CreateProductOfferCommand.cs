using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Commands.Create
{
    public class CreateProductOfferCommand : IRequest<int>
    {
        public int Id { get; set; }
        public required string Code { get; set; }

        public int ProductId { get; set; }

        public decimal DiscountPercent { get; set; }

        public DateTime ValidUntilUtc { get; set; }

    }
}

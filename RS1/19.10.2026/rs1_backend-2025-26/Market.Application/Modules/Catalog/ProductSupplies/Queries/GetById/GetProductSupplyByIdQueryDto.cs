using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Queries.GetById
{
    public class GetProductSupplyByIdQueryDto
    {
        public required int id { get; init; }

        public required string code { get; set; }
        public int productId { get; set; }
        public string productName { get; set; }
        public decimal unitCost { get; set; }
        public int quantity { get; set; }
        public DateTime excpectedAtUtc { get; set; }
        public bool isReceived { get; set; }
    }
}

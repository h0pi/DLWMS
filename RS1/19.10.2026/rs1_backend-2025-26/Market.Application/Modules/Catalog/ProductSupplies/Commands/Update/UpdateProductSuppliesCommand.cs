using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Commands.Update;

    public  class UpdateProductSuppliesCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public  int id { get; set; }

        public string code { get; set; }
        public int productId { get; set; }
        public decimal unitCost { get; set; }
        public int quantity { get; set; }
        public DateTime excpectedAtUtc { get; set; }
        public bool isReceived { get; set; }
    }



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Proformas.Commands.Create
{
    public class CreateProformaCommand : IRequest<int>
    {
        public required string Number { get; set; }
        public required string CustomerName { get; set; }
        public  string? Note { get; set; }

        public List<CreateProformaCommandItem> Items { get; set; } = [];
    }

    public class CreateProformaCommandItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}

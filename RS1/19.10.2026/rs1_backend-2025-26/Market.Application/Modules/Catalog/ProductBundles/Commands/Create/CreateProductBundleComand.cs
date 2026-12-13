using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductBundles.Commands.Create
{
    public class CreateProductBundleCommand : IRequest<int>
    {
        public required string Code { get; set; }

        public required string Name { get; set; }

        public int DiscountPercent { get; set; }


        public List<CreateProductBundleCommandItem> Items { get; set; } = [];
    }

    public class CreateProductBundleCommandItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}

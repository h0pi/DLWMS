using Market.Application.Modules.Catalog.Products.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Queries.List
{
    public sealed class ListProductReservationsQuery : BasePagedQuery<ListProductReservationsQueryDto>
    {
        public int? productId { get; set; } = null;
        public bool? onlyActive { get; set; }
    }
}

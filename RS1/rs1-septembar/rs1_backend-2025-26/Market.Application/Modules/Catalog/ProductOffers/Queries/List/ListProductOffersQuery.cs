using Market.Application.Modules.Catalog.ProductCategories.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Queries.List
{
    public class ListProductOffersQuery : BasePagedQuery<ListProductOffersQueryDto>
    {
        public int? ProductId { get; init; }
        public bool? OnlyActive { get; init; }
    }
}

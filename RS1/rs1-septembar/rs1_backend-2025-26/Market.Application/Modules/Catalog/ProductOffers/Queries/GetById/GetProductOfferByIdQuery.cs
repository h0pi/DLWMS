using Market.Application.Modules.Catalog.ProductCategories.Queries.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Queries.GetById
{
    public class GetProductOfferByIdQuery : IRequest<GetProductOfferByIdQueryDto>
    {
        public int? Id { get; set; }

    }
}

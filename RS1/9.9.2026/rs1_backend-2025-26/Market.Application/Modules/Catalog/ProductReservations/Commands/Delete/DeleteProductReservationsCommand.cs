using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Delete
{
    public class DeleteProductReservationsCommand : IRequest<Unit>
    {
        public required int Id { get; set; }
    }

}

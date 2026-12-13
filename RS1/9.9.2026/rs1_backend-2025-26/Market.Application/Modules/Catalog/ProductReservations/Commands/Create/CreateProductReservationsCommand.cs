using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Create
{
    public class CreateProductReservationsCommand : IRequest<int>
    {
        public required string Code { get; init; }
        public required int ProductId { get; set; }
        public required int Quantity { get; set; }
        public required DateTime ReservedUntilUtc { get; set; }
        public  bool IsCancelled { get; init; }
    }
}

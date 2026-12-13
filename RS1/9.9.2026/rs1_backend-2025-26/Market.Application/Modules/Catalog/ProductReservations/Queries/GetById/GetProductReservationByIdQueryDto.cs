using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Queries.GetById
{
    public class GetProductReservationByIdQueryDto
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public int ProductId { get; set; }
        public required string? ProductName { get; set; }
        public required int Quantity { get; set; }
        public required DateTime ReservedUntilUtc { get; set; }
        public required bool IsCancelled { get; set; }
    }
}

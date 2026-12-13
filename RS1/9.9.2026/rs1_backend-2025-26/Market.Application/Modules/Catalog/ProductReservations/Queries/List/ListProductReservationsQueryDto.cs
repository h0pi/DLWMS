using Market.Application.Modules.Catalog.Products.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Queries.List
{
    public sealed class ListProductReservationsQueryDto 
    {
        public required int Id { get; init; }
        public required string Code { get; init; }
        public required string? ProductName { get; set; }
        public required decimal ProductPrice { get; set; }
        public required int Quantity { get; set; }
        public required decimal ReservationValue { get; set; }
        public required DateTime ReservedUntilUtc{ get; set; }
        public required bool IsCancelled { get; init; }
        public ReservationStateType State { get; set; }
    }
}

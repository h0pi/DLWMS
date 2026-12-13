using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Update
{
    public class UpdateProductReservationsCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public  string Code { get; init; }
        public  int ProductId { get; set; }
        public  int Quantity { get; set; }
        public  DateTime ReservedUntilUtc { get; set; }
        public  bool IsCancelled { get; init; }

    }

}

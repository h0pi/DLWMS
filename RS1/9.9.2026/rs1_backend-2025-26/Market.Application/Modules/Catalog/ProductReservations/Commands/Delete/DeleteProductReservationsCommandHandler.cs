using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Delete
{
    public class DeleteProductReservationsCommandHandler(
     IAppDbContext context,
     IAppCurrentUser appCurrentUser) : IRequestHandler<DeleteProductReservationsCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteProductReservationsCommand request, CancellationToken cancellationToken)
        {
            if (!appCurrentUser.IsAdmin)
                throw new MarketBusinessRuleException("123", "Samo admin moze brisati.");

            var product = await context.ProductReservations
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (product is null)
                throw new MarketNotFoundException("Proizvod nije pronađena.");

            if(!product.IsCancelled) throw new MarketNotFoundException("Proizvod nije pronađena.");


            context.ProductReservations.Remove(product);
            await context.SaveChangesAsync(cancellationToken);

            // Invalidate catalog cache

            return Unit.Value;
        }
    }
}

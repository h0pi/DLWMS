using Market.Application.Abstractions.Caching;
using Market.Application.Modules.Catalog.Products.Commands.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Commands.Delete
{
    public class DeleteProductSuppliesCommandHandler(
     IAppDbContext context,
     IAppCurrentUser appCurrentUser) : IRequestHandler<DeleteProductSuppliesCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteProductSuppliesCommand request, CancellationToken cancellationToken)
        {
            if (!appCurrentUser.IsAdmin)
                throw new MarketBusinessRuleException("123", "Samo admin moze brisati.");

            var product = await context.ProductSupplies
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);



            if (product is null)
                throw new MarketNotFoundException("Proizvod nije pronađena.");

            if(product.IsReceived) throw new MarketNotFoundException("Posiljka je primljena.");

            context.ProductSupplies.Remove(product);
            await context.SaveChangesAsync(cancellationToken);

            // Invalidate catalog cache

            return Unit.Value;
        }
    }
}

using Market.Application.Modules.Sales.Orders.Commands.Create;
using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Sales.Proformas.Commands.Create
{
    public class CreateProformaCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateProformaCommand, int>
    {
        public async Task<int> Handle(CreateProformaCommand request, CancellationToken ct)
        {
            var number = request.Number.Trim();
            var note = request.Note?.Trim();

            var postoji = await ctx.Proformas.FirstOrDefaultAsync(x => x.Number.Trim().ToLower() == number.ToLower(), ct);
            if (postoji != null) { throw new MarketConflictException(message: "Proizvod sa ovim brojem vec postoji"); }

            if(request.Items.Select(x=>x.ProductId).Distinct().Count() != request.Items.Count()) { throw new MarketConflictException(message: "Ne smije biti vise istih proizvoda."); }
            if(request.Items.Count() > 5 && string.IsNullOrWhiteSpace(note)) { throw new MarketConflictException(message: "Note ne smije biti prazan ako ima vise od 5 proizvoda!"); }

            #region Create order and set basic properties
            var order = new ProformaEntity
            {
                Number = request.Number,
                CustomerName=request.CustomerName,
                ItemsCount = request.Items.Count(),
                TotalAmount = 0m, //
                Note = request.Note
            };
            ctx.Proformas.Add(order);
            #endregion

            #region Load products from database and prepare a map

            List<int> productIds = request.Items.Select(ri => ri.ProductId).ToList(); 

            List<ProductEntity> products = await ctx.Products
                .Where(p => productIds.Contains(p.Id)) 
                .AsNoTracking()
                .ToListAsync(ct);

            Dictionary<int, ProductEntity> productsMap = products.ToDictionary(x => x.Id);
            #endregion

            #region Create order items and calculate totals
            

            foreach (var item in request.Items)
            {
                ProductEntity? product = productsMap.GetValueOrDefault(item.ProductId); //<--- bolja performansa O(n) jer koristi dictionary

                if (product is null)
                {
                    throw new ValidationException(message: $"Invalid productId {item.ProductId}.");
                }

                decimal lineAmount = RoundMoney(product.Price * item.Quantity);

                var orderItem = new ProformaItemEntity
                {
                    Proforma = order,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    LineAmount = lineAmount,
                };

                ctx.ProformaItems.Add(orderItem);
                order.TotalAmount += RoundMoney(orderItem.LineAmount);
            }
            #endregion

            await ctx.SaveChangesAsync(ct);

            return order.Id;
        }

        private static decimal RoundMoney(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}

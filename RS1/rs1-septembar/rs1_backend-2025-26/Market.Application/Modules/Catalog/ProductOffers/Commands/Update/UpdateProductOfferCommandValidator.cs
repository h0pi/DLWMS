using Market.Application.Modules.Catalog.ProductOffers.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Commands.Update
{
    public sealed class UpdateProductOfferCommandValidator
     : AbstractValidator<UpdateProductOfferCommand>
    {
        public UpdateProductOfferCommandValidator()
        {
            RuleFor(x => x.Code)
         .NotEmpty().WithMessage("Oznaka je obavezna.")
         .Must(c => c.Trim().Length >= 5 && c.Trim().Length <= ProductOfferEntity.Constraints.CodeMaxLength)
             .WithMessage("Oznaka mora imati između 5 i 20 znakova.")
         .Must(c => c.Trim().StartsWith("OFF-", StringComparison.Ordinal))
             .WithMessage("Oznaka mora počinjati sa OFF-.");

            RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("Proizvod je obavezan.");

            RuleFor(x => x.DiscountPercent)
                .GreaterThan(0m).WithMessage("Popust mora biti veći od 0.")
                .LessThanOrEqualTo(50m).WithMessage("Popust može biti najviše 50.")
                .Must(p => decimal.Round(p, 2) == p).WithMessage("Popust može imati najviše dvije decimale.");

            RuleFor(x => x.ValidUntilUtc)
                .NotEmpty().WithMessage("Datum važenja je obavezan.")
                .Must(d => d.Date >= DateTime.UtcNow.Date)
                    .WithMessage("Datum ne smije biti prije današnjeg.");
        }
    }
}

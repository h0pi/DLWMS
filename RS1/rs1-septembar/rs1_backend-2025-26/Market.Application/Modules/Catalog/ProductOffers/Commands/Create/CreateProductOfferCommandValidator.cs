using Market.Application.Modules.Catalog.ProductCategories.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductOffers.Commands.Create
{
    public sealed class CreateProductOfferCommandValidator
     : AbstractValidator<CreateProductOfferCommand>
    {
        public CreateProductOfferCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required.")
                .Must(c => c.Length >= 5).WithMessage("Code has to be at least 5 chars long")
                .MaximumLength(ProductOfferEntity.Constraints.CodeMaxLength).WithMessage($"Code can be at most {ProductOfferEntity.Constraints.CodeMaxLength} characters long.")
                .Must(c => c.Trim().StartsWith("OFF-", StringComparison.Ordinal)).WithMessage("Code has to start with OFF-");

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

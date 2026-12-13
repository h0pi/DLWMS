using Market.Application.Modules.Catalog.Products.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductSupplies.Commands.Create
{
    public sealed class CreateProductSuppliesCommandValidator : AbstractValidator<CreateProductSuppliesCommand>
    {
        public CreateProductSuppliesCommandValidator()
        {
            RuleFor(x => x.code)
                .NotEmpty().WithMessage("Code is required.")
                .Must(c=>c.Trim().StartsWith("NAB-", StringComparison.Ordinal)).WithMessage("Code has to start with NAB-")
                .MaximumLength(20).WithMessage("Code cannot exceed 20 characters.")
                .MinimumLength(5).WithMessage("Code needs at least 5 characters");

            RuleFor(x => x.productId)
                .NotEmpty().WithMessage("Product id is required.")
               .GreaterThan(0).WithMessage("Product id  must be greater than 0.");

            RuleFor(x => x.quantity)
                .NotEmpty().WithMessage("Quantity is required.")
                .InclusiveBetween(1, 1000).WithMessage("Quantity has to be between 1 and 1000.");

            RuleFor(x => x.unitCost)
                .NotEmpty().WithMessage("unitCost is required.")
                .GreaterThan(0).WithMessage("unitCost has to be greater than 0.");

            RuleFor(x => x.excpectedAtUtc)
                 .NotEmpty().WithMessage("excpectedAtUtc is required.")
                .Must(e => e.Date >= DateTime.UtcNow.Date).WithMessage("Date cannot be in the past");
        }
    }

}

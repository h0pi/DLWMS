using Market.Application.Modules.Sales.Orders.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Market.Application.Modules.Sales.Proformas.Commands.Create
{
    public sealed class CreateProformaCommandValidator : AbstractValidator<CreateProformaCommand>
    {
        public CreateProformaCommandValidator()
        {
            RuleFor(x => x.Number)
                .MinimumLength(5).WithMessage("Number needs at least 5 chars.")
                .MaximumLength(20).WithMessage("Number cannot exceed 20 characters.")
                .Must(n => n.Trim().StartsWith("PR-")).WithMessage("Number has to start with PR-");

            RuleFor(x => x.Note)
                .MaximumLength(500).WithMessage("Note cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Note));

            RuleFor(x => x.CustomerName)
                .NotEmpty().WithMessage("Customer is required")
               .MaximumLength(200).WithMessage("Customer cannot exceed 200 characters.");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Order must contain at least one item.");

            RuleForEach(x => x.Items)
                .SetValidator(new CreateProformaCommandItemValidator());

        }
    }

    public sealed class CreateProformaCommandItemValidator : AbstractValidator<CreateProformaCommandItem>
    {
        public CreateProformaCommandItemValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("ProductId must be greater than 0.");

            RuleFor(x => x.Quantity)
                .InclusiveBetween(1,1000).WithMessage("Quantity must be between 1 and 999.");
        }
    }

}

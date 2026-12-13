using Market.Application.Modules.Catalog.ProductReservations.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Catalog.ProductReservations.Commands.Update
{
    public sealed class UpdateProductReservationsCommandValidator : AbstractValidator<UpdateProductReservationsCommand>
    {
        public UpdateProductReservationsCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required.")
                .Must(x => x.StartsWith("REZ-")).WithMessage("Code has to start with REZ-")
                .MaximumLength(20).WithMessage("Product name cannot exceed 20 characters.")
                .MinimumLength(5).WithMessage("Code needs at least 5 chars");

            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product is required.")
                .GreaterThan(0).WithMessage("Product is required");

            RuleFor(x => x.Quantity)
                .NotEmpty().WithMessage("Quantity is required.")
                .InclusiveBetween(1, 1000).WithMessage("Quantity must be greater than 0 and less than 1001.");

            RuleFor(x => x.ReservedUntilUtc)
                .NotEmpty().WithMessage("Date is required.")
                .Must(x => x.Date >= DateTime.UtcNow.Date).WithMessage("Date cannot be in the past");
        }
    }
}

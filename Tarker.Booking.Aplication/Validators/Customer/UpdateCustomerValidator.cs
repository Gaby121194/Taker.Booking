using FluentValidation;
using Tarker.Booking.Aplication.Database.Customer.Command.UpdateCustomer;

namespace Tarker.Booking.Aplication.Validators.Customer
{
    public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerModel>
    {
        public UpdateCustomerValidator() { 
        RuleFor(x => x.FullName).NotEmpty().NotNull().MaximumLength(50);
            RuleFor(x => x.DocumentNumber).NotEmpty().NotNull().MaximumLength(10);
            RuleFor(x => x.CustomerId).GreaterThan(0).NotNull();
        }
    }
}

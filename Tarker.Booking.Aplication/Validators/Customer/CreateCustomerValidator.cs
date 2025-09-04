using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Database.Customer.Command.CreateCustomer;

namespace Tarker.Booking.Aplication.Validators.Customer
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerModel>
    {
        public CreateCustomerValidator() { 
        RuleFor(x => x.FullName).NotEmpty().NotNull().MaximumLength(50);
            RuleFor(x => x.DocumentNumber).NotEmpty().NotNull().MaximumLength(10);
        }
    }
}

using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking;

namespace Tarker.Booking.Aplication.Validators.Booking
{
    public class CreateBookingValidator : AbstractValidator<CreateBookingModel>
    {
        public CreateBookingValidator()
        {
            RuleFor(x => x.CustomerId).GreaterThan(0).NotNull();
            RuleFor(x => x.UserId).GreaterThan(0).NotNull();
            RuleFor(x => x.Code).NotEmpty().NotNull().MaximumLength(50);
            RuleFor(x => x.Type).NotEmpty().NotNull().MaximumLength(50);
            RuleFor(x => x.RegisterDate).NotEmpty().NotNull();
        }
    }
}

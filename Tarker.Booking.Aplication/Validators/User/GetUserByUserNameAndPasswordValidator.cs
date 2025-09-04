using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Validators.User
{
    public class GetUserByUserNameAndPasswordValidator : AbstractValidator<(string userName, string password)>
    {
        public GetUserByUserNameAndPasswordValidator()
        {
            RuleFor(x => x.userName).NotNull()
                .NotEmpty().WithMessage("User name is required.")
                .MaximumLength(50).WithMessage("User name must not exceed 50 characters.");
            RuleFor(x => x.password).NotNull().NotEmpty().MaximumLength(10);
        }
    }
}

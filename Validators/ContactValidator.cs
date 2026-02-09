using BitsTestTask.Models;
using FluentValidation;

namespace BitsTestTask.Validators
{
    public class ContactValidator : AbstractValidator<Contact>
    {
        public ContactValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name is too long.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone is required.")
                .Matches(@"^\+?(\d[\d-. ]+)?(\([\d-. ]+\))?[\d-. ]+\d$")
                .WithMessage("Wrong format.");

            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0).WithMessage("Salary cannot be nagative.")
                .LessThan(1_000_000).WithMessage("Wrong data.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Birth date required.")
                .LessThan(DateTime.Now).WithMessage("Birth date cannot be in future.")
                .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("Birth date is older than usually.");

            RuleFor(x => x.Married)
                .NotNull().WithMessage("Need status.");
        }
    }
}

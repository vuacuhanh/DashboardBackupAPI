using BackupDashboardBE.BLL.DTOs.User;
using FluentValidation;


namespace BackupDashboardBE.BLL.Validators.UserValidator
{
    public class PUTProfileValidator : AbstractValidator<PUTProfileDto>
    {
        public PUTProfileValidator()
        {
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Email không đúng định dạng.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

        }
    }
}

using BackupDashboardBE.BLL.DTOs.User;
using FluentValidation;

namespace BackupDashboardBE.BLL.Validators.UserValidator
{
    public class PUTUserDtoValidator : AbstractValidator<PUTUserDto>
    {
        public PUTUserDtoValidator()
        {

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Email không đúng định dạng.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.NewPassword)
                .MinimumLength(6).WithMessage("Mật khẩu mới phải có ít nhất 6 ký tự.")
                .Matches(@"[A-Z]").WithMessage("Mật khẩu phải chứa ít nhất 1 chữ cái in hoa.")
                .Matches(@"[a-z]").WithMessage("Mật khẩu phải chứa ít nhất 1 chữ cái thường.")
                .Matches(@"[0-9]").WithMessage("Mật khẩu phải chứa ít nhất 1 chữ số.")
                .Matches(@"[\W_]").WithMessage("Mật khẩu phải chứa ít nhất 1 ký tự đặc biệt.")
                .When(x => !string.IsNullOrEmpty(x.NewPassword));
        }
    }
}

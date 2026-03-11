using BackupDashboardBE.BLL.DTOs.Auth;
using FluentValidation;

namespace BackupDashboardBE.BLL.Validators.AuthValidator
{
    public class ChangeMyPasswordValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangeMyPasswordValidator()
        {
            RuleFor(x => x.OldPassword)
                .NotEmpty().WithMessage("Mật khẩu cũ không được để trống.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Mật khẩu không được để trống.")
                .MinimumLength(7).WithMessage("Mật khẩu phải có hơn 6 ký tự (ít nhất 7 ký tự).")
                .Matches(@"[A-Z]").WithMessage("Mật khẩu phải chứa ít nhất 1 chữ cái in hoa.")
                .Matches(@"[a-z]").WithMessage("Mật khẩu phải chứa ít nhất 1 chữ cái thường.")
                .Matches(@"[0-9]").WithMessage("Mật khẩu phải chứa ít nhất 1 chữ số.")
                .Matches(@"[\W_]").WithMessage("Mật khẩu phải chứa ít nhất 1 ký tự đặc biệt.")
                .NotEqual(x => x.OldPassword).WithMessage("Trùng với mật khẩu cũ");

            RuleFor(x => x.ConfirmNewPassword)
                .NotEmpty().WithMessage("Xác nhận mật khẩu mới không được để trống.")
                .Equal(x => x.NewPassword).WithMessage("Mật khẩu không khớp");
        }
    }
}

using BackupDashboardBE.BLL.DTOs.Company;
using FluentValidation;


namespace BackupDashboardBE.BLL.Validators.Company
{
    public class POSTCompanyDtoValidator : AbstractValidator<POSTCompanyDto>
    {
        public POSTCompanyDtoValidator()
        {
            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("Tên công ty không được để trống.")
                .MaximumLength(255).WithMessage("Tên công ty tối đa 255 ký tự.");

            RuleFor(x => x.Phone)
                .Matches(@"^[0-9\-\+]{9,15}$").WithMessage("Số điện thoại không hợp lệ.")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

        }
    }
}

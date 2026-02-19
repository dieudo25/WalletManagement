using FluentValidation;
using WalletManagement.Domain.Enums;
using WalletManagement.Domain.ValueObjects;

namespace WalletManagement.Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Account name is required")
            .MaximumLength(100).WithMessage("Account name cannot exceed 100 characters");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Account type is required")
            .Must(BeValidAccountType).WithMessage("Invalid account type");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required")
            .Must(BeValidCurrency).WithMessage("Invalid currency code");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("Initial balance cannot be negative");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }

    private bool BeValidAccountType(string type)
        => Enum.TryParse<AccountType>(type, ignoreCase: true, out _);

    private bool BeValidCurrency(string currency)
    {
        try
        {
            Currency.Of(currency);
            return true;
        }
        catch
        {
            return false;
        }
    }
}

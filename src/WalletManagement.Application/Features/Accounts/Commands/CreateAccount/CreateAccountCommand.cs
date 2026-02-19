using MediatR;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Features.Accounts.Commands.CreateAccount;

public record CreateAccountCommand(
    string Name,
    string Type,
    string Currency,
    decimal InitialBalance,
    string? Description
) : IRequest<Result<CreateAccountResult>>;

public record CreateAccountResult(
    Guid AccountId,
    string Name,
    string Type,
    decimal Balance,
    string Currency
);

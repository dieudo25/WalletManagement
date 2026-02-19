using MediatR;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Features.Accounts.Queries.GetAccounts;

public record GetAccountsQuery : IRequest<Result<List<AccountDto>>>;

public record AccountDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public decimal Balance { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}

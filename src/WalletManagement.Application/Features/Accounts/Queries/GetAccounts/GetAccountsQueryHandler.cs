using MediatR;
using WalletManagement.Application.Common.Interfaces;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Features.Accounts.Queries.GetAccounts;

public class GetAccountsQueryHandler
    : IRequestHandler<GetAccountsQuery, Result<List<AccountDto>>>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ICurrentUser _currentUser;

    public GetAccountsQueryHandler(
        IAccountRepository accountRepository,
        ICurrentUser currentUser)
    {
        _accountRepository = accountRepository;
        _currentUser = currentUser;
    }

    public async Task<Result<List<AccountDto>>> Handle(
        GetAccountsQuery query,
        CancellationToken cancellationToken)
    {
        var accounts = await _accountRepository.GetByUserIdAsync(
            _currentUser.UserId,
            cancellationToken);

        var accountDtos = accounts
            .Select(a => new AccountDto
            {
                Id = a.ExternalId,
                Name = a.Name,
                Type = a.Type.ToString(),
                Balance = a.Balance,
                Currency = a.Currency.Code,
                Status = a.Status.ToString(),
                Description = a.Description,
                CreatedAt = a.CreatedAt
            })
            .ToList();

        return Result<List<AccountDto>>.Success(accountDtos);
    }
}

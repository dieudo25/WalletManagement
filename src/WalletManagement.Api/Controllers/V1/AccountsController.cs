using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WalletManagement.Application.Features.Accounts.Commands.CreateAccount;
using WalletManagement.Application.Features.Accounts.Queries.GetAccounts;

namespace WalletManagement.Api.Controllers.V1;

[Authorize]
public class AccountsController : ApiController
{
    private readonly IMediator _mediator;

    public AccountsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var result = await _mediator.Send(new GetAccountsQuery());
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount(CreateAccountCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using WalletManagement.Application.Features.Auth.Commands.Login;
using WalletManagement.Application.Features.Auth.Commands.Logout;
using WalletManagement.Application.Features.Auth.Commands.Refresh;
using WalletManagement.Application.Features.Auth.Commands.Register;

namespace WalletManagement.Api.Controllers.V1;

public class AuthController : ApiController
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutCommand command)
    {
        var result = await _mediator.Send(command);
        return HandleResult(result);
    }
}

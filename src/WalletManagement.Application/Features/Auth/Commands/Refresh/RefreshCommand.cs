using MediatR;
using WalletManagement.Application.Common.Models;
using WalletManagement.Application.Features.Auth.Commands.Login;

namespace WalletManagement.Application.Features.Auth.Commands.Refresh;

public record RefreshCommand(string RefreshToken) : IRequest<Result<LoginResult>>;

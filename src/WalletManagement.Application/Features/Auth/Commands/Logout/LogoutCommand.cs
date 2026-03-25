using MediatR;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Features.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken) : IRequest<Result>;

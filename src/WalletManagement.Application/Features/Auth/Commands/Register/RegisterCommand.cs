using MediatR;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName
) : IRequest<Result<RegisterResult>>;

public record RegisterResult(
    Guid UserId,
    string Email,
    string Message
);

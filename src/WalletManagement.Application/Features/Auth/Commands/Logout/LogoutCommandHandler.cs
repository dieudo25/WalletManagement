using MediatR;
using WalletManagement.Application.Common.Errors;
using WalletManagement.Application.Common.Interfaces;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(
        LogoutCommand command,
        CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(
            command.RefreshToken,
            cancellationToken);

        if (refreshToken is null || refreshToken.IsRevoked)
            return Errors.Auth.RefreshTokenNotFound();

        refreshToken.Revoke();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

using MediatR;
using Microsoft.Extensions.Configuration;
using WalletManagement.Application.Common.Errors;
using WalletManagement.Application.Common.Interfaces;
using WalletManagement.Application.Common.Models;
using WalletManagement.Application.Features.Auth.Commands.Login;
using WalletManagement.Domain.Entities;

namespace WalletManagement.Application.Features.Auth.Commands.Refresh;

public class RefreshCommandHandler
    : IRequestHandler<RefreshCommand, Result<LoginResult>>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public RefreshCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        IConfiguration configuration)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<Result<LoginResult>> Handle(
        RefreshCommand command,
        CancellationToken cancellationToken)
    {
        // Récupère le refresh token
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(
            command.RefreshToken,
            cancellationToken);

        if (refreshToken is null)
            return Errors.Auth.RefreshTokenNotFound();

        // Vérifie qu'il n'est pas révoqué
        if (refreshToken.IsRevoked)
        {
            // Token révoqué utilisé → possible vol
            // Révoque tous les tokens de cet utilisateur par sécurité
            await _refreshTokenRepository.RevokeAllByUserIdAsync(
                refreshToken.UserId,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Errors.Auth.RefreshTokenNotFound();
        }

        // Vérifie qu'il n'est pas expiré
        if (refreshToken.IsExpired)
            return Errors.Auth.InvalidToken();

        var user = refreshToken.User;

        // Génère de nouveaux tokens
        var accessToken = _jwtService.GenerateAccessToken(
            user.Id,
            user.ExternalId,
            user.Email.Value);

        var newRefreshTokenString = _jwtService.GenerateRefreshToken();

        var refreshTokenExpirationDays = int.Parse(
            _configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");

        var newRefreshToken = RefreshToken.Create(
            user.Id,
            newRefreshTokenString,
            DateTimeOffset.UtcNow.AddDays(refreshTokenExpirationDays));

        // Révoque l'ancien et enregistre le nouveau (Refresh Token Rotation)
        refreshToken.Revoke(newRefreshTokenString);
        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new LoginResult(
            accessToken,
            newRefreshTokenString,
            newRefreshToken.ExpiresAt,
            new UserDto(
                user.ExternalId,
                user.Email.Value,
                user.FirstName,
                user.LastName));
    }
}

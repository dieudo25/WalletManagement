namespace WalletManagement.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(int userId, Guid externalId, string email);
    string GenerateRefreshToken();
    int? ValidateToken(string token);
}

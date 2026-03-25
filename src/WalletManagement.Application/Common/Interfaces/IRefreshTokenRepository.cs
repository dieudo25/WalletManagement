using WalletManagement.Domain.Entities;

namespace WalletManagement.Application.Common.Interfaces;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<List<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task RevokeAllByUserIdAsync(int userId, CancellationToken cancellationToken = default);
}

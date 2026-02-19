namespace WalletManagement.Application.Common.Interfaces;

public interface ICurrentUser
{
    int UserId { get; }
    Guid ExternalId { get; }
    string Email { get; }
    bool IsAuthenticated { get; }
}

using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using WalletManagement.Application.Common.Interfaces;

namespace WalletManagement.Infrastructure.Identity;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return userIdClaim != null ? int.Parse(userIdClaim) : 0;
        }
    }

    public Guid ExternalId
    {
        get
        {
            var externalIdClaim = _httpContextAccessor.HttpContext?.User
                .FindFirst("external_id")?.Value;

            return externalIdClaim != null ? Guid.Parse(externalIdClaim) : Guid.Empty;
        }
    }

    public string Email
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }
    }

    public bool IsAuthenticated
    {
        get
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }
    }
}

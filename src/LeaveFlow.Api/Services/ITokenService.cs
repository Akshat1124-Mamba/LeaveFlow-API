using LeaveFlow.Api.Entities;

namespace LeaveFlow.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(AppUser user);
}

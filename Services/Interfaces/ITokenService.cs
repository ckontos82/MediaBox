using MediaBox.Models;

namespace MediaBox.Services.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(AppUser user, IList<string> roles);
    (string token, DateTime expiresUtc) CreateRefreshToken();
}

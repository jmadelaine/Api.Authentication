using Api.Authentication.Models.Tokens;

namespace Api.Authentication.Services.Interfaces
{
    public interface ITokenService
    {
        IAccessToken CreateAccessToken(string userId);
        IRefreshToken CreateRefreshToken(string userId);
        bool TryParseAccessToken(string token, out IAccessToken accessToken);
        bool TryParseRefreshToken(string token, out IRefreshToken refreshToken);
        bool VerifyAccessToken(IAccessToken accessToken);
        bool VerifyRefreshToken(IRefreshToken refreshToken);
    }
}
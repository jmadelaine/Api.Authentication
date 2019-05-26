using Api.Authentication.Models.Tokens;

namespace Api.Authentication.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateAccessToken(string userId);
        string CreateRefreshToken(string userId);
        string CreatePasswordResetToken(string userEmail);
        bool TryParseAccessToken(string token, out IAccessToken accessToken);
        bool TryParseRefreshToken(string token, out IRefreshToken refreshToken);
        bool TryParsePasswordResetToken(string token, out IPasswordResetToken passwordResetToken);
        bool VerifyAccessToken(IAccessToken accessToken);
        bool VerifyRefreshToken(IRefreshToken refreshToken);
        bool VerifyPasswordResetToken(IPasswordResetToken refreshToken);
    }
}
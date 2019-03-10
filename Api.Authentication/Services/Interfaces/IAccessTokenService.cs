using Api.Authentication.Models.AccessToken;

namespace Api.Authentication.Services.Interfaces
{
    public interface IAccessTokenService
    {
        string CreateToken(string userId);
    }
}
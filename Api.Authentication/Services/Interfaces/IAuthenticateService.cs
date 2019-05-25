using Api.Authentication.Models.Authenticate;

namespace Api.Authentication.Services.Interfaces
{
    public interface IAuthenticateService
    {
        AuthenticateResponse Credentials(AuthenticateCredentialsRequest req);
        AuthenticateResponse Token(AuthenticateTokenRequest req);
    }
}

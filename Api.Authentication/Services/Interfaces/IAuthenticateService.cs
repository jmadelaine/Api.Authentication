using Api.Authentication.Models.Authenticate;

namespace Api.Authentication.Services.Interfaces
{
    public interface IAuthenticateService
    {
        void SignUp(SignUpRequest req);
        AuthenticateResponse SignInWithCredentials(SignInCredentialsRequest req);
        AuthenticateResponse SignInWithToken(SignInTokenRequest req);
    }
}

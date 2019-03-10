using Api.Authentication.Models.Sign;

namespace Api.Authentication.Services.Interfaces
{
    public interface ISignService
    {
        void SignUp(SignUpRequest req);
        SignInResponse SignIn(SignInRequest req);
        void SignOut();
    }
}
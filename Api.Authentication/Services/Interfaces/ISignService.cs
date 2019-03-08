using Api.Authentication.Models.Sign;

namespace Api.Authentication.Services.Interfaces
{
    public interface ISignService
    {
        void SignUp(string reqId, SignUpRequest req);
        SignInResponse SignIn(string reqId, SignInRequest req);
        void SignOut(string reqId);
    }
}
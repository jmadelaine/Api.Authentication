namespace Api.Authentication.Models.Authenticate
{
    public class SignInTokenRequest
    {
        public SignInTokenRequest(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        public string RefreshToken{ get; }
    }
}

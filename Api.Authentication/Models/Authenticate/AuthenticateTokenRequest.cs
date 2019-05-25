namespace Api.Authentication.Models.Authenticate
{
    public class AuthenticateTokenRequest
    {
        public AuthenticateTokenRequest(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        public string RefreshToken{ get; }
    }
}

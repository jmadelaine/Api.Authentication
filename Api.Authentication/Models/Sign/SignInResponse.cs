namespace Api.Authentication.Models.Sign
{
    public class SignInResponse
    {
        public SignInResponse(string accessToken)
        {
            AccessToken = accessToken;
        }

        public string AccessToken { get; }
    }
}
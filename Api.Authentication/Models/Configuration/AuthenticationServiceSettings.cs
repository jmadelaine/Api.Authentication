namespace Api.Authentication.Models.Configuration
{
    public class AuthenticationServiceSettings
    {
        public int AccessTokenLifetimeInSeconds { get; set; }
        public int MaxFailedSignInAttempts { get; set; }
    }
}

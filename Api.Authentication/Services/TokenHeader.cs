namespace Api.Authentication.Services
{
    public class TokenPayload
    {
        public TokenPayload(int lifetimeInSeconds, string email)
        {
            LifetimeInSeconds = lifetimeInSeconds;
            Email = email;
        }

        public int LifetimeInSeconds { get; }
        public string Email { get; }
    }
}
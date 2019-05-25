namespace Api.Authentication.Models.Authenticate
{
    public class AuthenticateCredentialsRequest
    {
        public AuthenticateCredentialsRequest(string email, string password)
        {
            Email = email;
            Password = password;
        }

        public string Email { get; }
        public string Password { get; }
    }
}

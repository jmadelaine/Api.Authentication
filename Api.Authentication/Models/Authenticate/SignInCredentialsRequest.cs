namespace Api.Authentication.Models.Authenticate
{
    public class SignInCredentialsRequest
    {
        public SignInCredentialsRequest(string email, string password)
        {
            Email = email;
            Password = password;
        }

        public string Email { get; }
        public string Password { get; }
    }
}

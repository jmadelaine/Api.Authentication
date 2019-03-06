namespace Api.Authentication.Models.Sign
{
    public class SignUpRequest
    {
        public SignUpRequest (string email, string username, string password)
        {
            Email = email;
            Username = username;
            Password = password;
        }

        public string Email
        {
            get;
        }
        public string Username
        {
            get;
        }
        public string Password
        {
            get;
        }
    }
}
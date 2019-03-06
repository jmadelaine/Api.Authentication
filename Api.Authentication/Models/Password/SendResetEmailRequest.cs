namespace Api.Authentication.Models.Password
{
    public class SendResetEmailRequest
    {
        public SendResetEmailRequest (string email)
        {
            Email = email;
        }

        public string Email
        {
            get;
        }
    }
}
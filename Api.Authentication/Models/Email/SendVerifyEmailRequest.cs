namespace Api.Authentication.Models.Email
{
    public class SendVerifyEmailRequest
    {
        public SendVerifyEmailRequest(string email)
        {
            Email = email;
        }

        public string Email { get; }
    }
}
namespace Api.Authentication.Models.Email
{
    public class EmailVerifyRequest
    {
        public EmailVerifyRequest(string verificationToken)
        {
            VerificationToken = verificationToken;
        }

        public string VerificationToken { get; }
    }
}
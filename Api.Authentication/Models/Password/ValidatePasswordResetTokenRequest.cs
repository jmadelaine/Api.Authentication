namespace Api.Authentication.Models.Password
{
    public class ValidatePasswordResetTokenRequest
    {
        public ValidatePasswordResetTokenRequest(string resetToken)
        {
            ResetToken = resetToken;
        }

        public string ResetToken { get; }
    }
}
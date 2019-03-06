namespace Api.Authentication.Models.Password
{
    public class PasswordResetRequest
    {
        public PasswordResetRequest (string resetToken, string newPassword)
        {
            ResetToken = resetToken;
            NewPassword = newPassword;
        }

        public string ResetToken
        {
            get;
        }
        public string NewPassword
        {
            get;
        }
    }
}
namespace Api.Authentication.Models.Password
{
    public class PasswordChangeRequest
    {
        public PasswordChangeRequest (string oldPassword, string newPassword)
        {
            OldPassword = oldPassword;
            NewPassword = newPassword;
        }

        public string OldPassword
        {
            get;
        }
        public string NewPassword
        {
            get;
        }
    }
}
using Api.Authentication.Models.Password;

namespace Api.Authentication.Services.Interfaces
{
    public interface IPasswordService
    {
        void Change(PasswordChangeRequest req);
        void Reset(PasswordResetRequest req);
        void ValidateResetToken(ValidatePasswordResetTokenRequest req);
        void SendResetEmail(SendResetEmailRequest req);
    }
}
using Api.Authentication.Models.Password;

namespace Api.Authentication.Services.Interfaces
{
    public interface IPasswordService
    {
        void Change (string reqId, PasswordChangeRequest req);
        void Reset (string reqId, PasswordResetRequest req);
        void SendResetEmail (string reqId, SendResetEmailRequest req);
    }
}
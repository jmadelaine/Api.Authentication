using Api.Authentication.Models.Email;

namespace Api.Authentication.Services.Interfaces
{
    public interface IEmailService
    {
        void Change(EmailChangeRequest req);
        void Verify(EmailVerifyRequest req);
        void SendVerifyEmail(SendVerifyEmailRequest req);
    }
}
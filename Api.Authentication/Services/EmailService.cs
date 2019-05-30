using System;
using Api.Authentication.Models.Email;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Api.Authentication.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IDatabaseAccessService _databaseAccessService;

        public void Change(EmailChangeRequest req)
        {
            throw new NotImplementedException();
        }

        public void SendVerifyEmail(SendVerifyEmailRequest req)
        {
            throw new NotImplementedException();
        }

        public void Verify(EmailVerifyRequest req)
        {
            throw new NotImplementedException();
        }
    }
}
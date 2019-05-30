using Api.Authentication.Helpers;
using Api.Authentication.Models.Email;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Authentication.Controllers
{
    [Route("auth/v1/email")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public class EmailController : Controller
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("change")]
        public IActionResult Change([FromBody] EmailChangeRequest req)
        {
            try
            {
                _emailService.Change(req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("verify")]
        public IActionResult Verify([FromBody] EmailVerifyRequest req)
        {
            try
            {
                _emailService.Verify(req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("sendverifyemail")]
        public IActionResult SendVerifyEmail([FromBody] SendVerifyEmailRequest req)
        {
            try
            {
                _emailService.SendVerifyEmail(req);
                return new OkResult();
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }
    }
}
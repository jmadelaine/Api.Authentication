using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Password;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Authentication.Controllers
{
    [Route("auth/v1/password")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public class PasswordController : Controller
    {
        private readonly IPasswordService _passwordService;

        public PasswordController(IPasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        [HttpPost("change")]
        public IActionResult Change([FromBody] PasswordChangeRequest req)
        {
            try
            {
                _passwordService.Change(req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("reset")]
        public IActionResult Reset([FromBody] PasswordResetRequest req)
        {
            try
            {
                _passwordService.Reset(req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("validateResetToken")]
        public IActionResult ValidateResetToken([FromBody] ValidatePasswordResetTokenRequest req)
        {
            try
            {
                _passwordService.ValidateResetToken(req);
                return new OkResult();
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("sendresetemail")]
        public IActionResult SendResetEmail([FromBody] SendResetEmailRequest req)
        {
            try
            {
                _passwordService.SendResetEmail(req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }
    }
}
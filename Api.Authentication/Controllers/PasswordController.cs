using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Password;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Authentication.Controllers
{
    [Route ("auth/password")]
    [Consumes ("application/json")]
    [Produces ("application/json")]
    public class PasswordController : Controller
    {
        private readonly IPasswordService _passwordService;

        public PasswordController (IPasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        [HttpPost ("change")]
        public IActionResult Change ([FromHeader (Name = "X-Request-ID")] string reqId, [FromBody] PasswordChangeRequest req)
        {
            try
            {
                _passwordService.Change (reqId, req);
                return new OkResult ();
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException (e);
            }
        }

        [HttpPost ("reset")]
        public IActionResult Reset ([FromHeader (Name = "X-Request-ID")] string reqId, [FromBody] PasswordResetRequest req)
        {
            try
            {
                _passwordService.Reset (reqId, req);
                return new OkResult ();
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException (e);
            }
        }

        [HttpPost ("sendresetemail")]
        public IActionResult SendResetEmail ([FromHeader (Name = "X-Request-ID")] string reqId, [FromBody] SendResetEmailRequest req)
        {
            try
            {
                _passwordService.SendResetEmail (reqId, req);
                return new OkResult ();
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException (e);
            }
        }
    }
}
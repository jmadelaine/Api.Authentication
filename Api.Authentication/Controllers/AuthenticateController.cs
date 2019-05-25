using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Authenticate;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Authentication.Controllers
{
    [Route("auth/v1/authenticate")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public class AuthenticateController : Controller
    {
        private readonly IAuthenticateService _authenticateService;

        public AuthenticateController(IAuthenticateService authenticateService)
        {
            _authenticateService = authenticateService;
        }

        [HttpPost("credentials")]
        public IActionResult Credentials([FromBody] AuthenticateCredentialsRequest req)
        {
            try
            {
                var result = _authenticateService.Credentials(req);
                return ResponseFormatHelpers.FormatSuccesfulResult(result);
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }

        [HttpPost("token")]
        public IActionResult Token([FromBody] AuthenticateTokenRequest req)
        {
            try
            {
                var result = _authenticateService.Token(req);
                return ResponseFormatHelpers.FormatSuccesfulResult(result);
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }
    }
}
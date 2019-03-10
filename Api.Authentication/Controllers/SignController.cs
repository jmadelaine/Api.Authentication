using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Sign;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api.Authentication.Controllers
{
    [Route("auth/sign")]
    [Consumes("application/json")]
    [Produces("application/json")]
    public class SignController : Controller
    {
        private readonly ISignService _signService;

        public SignController(ISignService signService)
        {
            _signService = signService;
        }

        [HttpPost("up")]
        public IActionResult SignUp([FromBody] SignUpRequest req)
        {
            try
            {
                _signService.SignUp(req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }

        [HttpPost("in")]
        public IActionResult SignIn([FromBody] SignInRequest req)
        {
            try
            {
                var result = _signService.SignIn(req);
                return ResponseFormatHelpers.FormatSuccesfulResult(result);
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }

        [HttpPost("out")]
        public IActionResult SignOut([FromBody] SignOutRequest req)
        {
            try
            {
                _signService.SignOut();
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }
    }
}
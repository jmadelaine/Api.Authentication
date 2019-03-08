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
        public IActionResult SignUp([FromHeader(Name = "X-Request-ID")] string reqId, [FromBody] SignUpRequest req)
        {
            try
            {
                _signService.SignUp(reqId, req);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }

        [HttpPost("in")]
        public IActionResult SignIn([FromHeader(Name = "X-Request-ID")] string reqId, [FromBody] SignInRequest req)
        {
            try
            {
                var result = _signService.SignIn(reqId, req);
                return ResponseFormatHelpers.FormatSuccesfulResult(result);
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }

        [HttpPost("out")]
        public IActionResult SignOut([FromHeader(Name = "X-Request-ID")] string reqId, [FromBody] SignOutRequest req)
        {
            try
            {
                _signService.SignOut(reqId);
                return new OkResult();
            }
            catch(AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceException(e);
            }
        }
    }
}
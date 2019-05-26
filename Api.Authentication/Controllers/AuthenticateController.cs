using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Authenticate;
using Api.Authentication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;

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

        [HttpPost("signUp")]
        public IActionResult SignUp([FromBody] SignUpRequest req)
        {
            try
            {
                _authenticateService.SignUp(req);
                return new OkResult();
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("signIn/credentials")]
        public IActionResult SignInWithCredentials([FromBody] SignInCredentialsRequest req)
        {
            try
            {
                var result = _authenticateService.SignInWithCredentials(req);
                return ResponseFormatHelpers.FormatSuccesfulResult(result);
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }

        [HttpPost("signIn/token")]
        public IActionResult SignInWithToken([FromBody] SignInTokenRequest req)
        {
            try
            {
                var result = _authenticateService.SignInWithToken(req);
                return ResponseFormatHelpers.FormatSuccesfulResult(result);
            }
            catch (AuthenticationServiceException e)
            {
                return ResponseFormatHelpers.FormatAuthenticationServiceExceptionResult(e);
            }
        }
    }
}
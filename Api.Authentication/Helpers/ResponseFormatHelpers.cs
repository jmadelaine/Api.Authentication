using Api.Authentication.Models.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Api.Authentication.Helpers
{
    public static class ResponseFormatHelpers
    {
        public static IActionResult FormatSuccesfulResult(object result)
        {
            return new OkObjectResult(result);
        }

        public static IActionResult FormatAuthenticationServiceExceptionResult(AuthenticationServiceException e)
        {
            var error = new AuthenticationServiceError
            {
                Code = e.Code,
                Source = e.Source,
                Message = e.Message
            };

            return new BadRequestObjectResult(error);
        }
    }
}
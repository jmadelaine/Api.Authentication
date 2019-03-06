using System;

namespace Api.Authentication.Models.Exceptions
{
    public class AuthenticationServiceException : Exception
    {
        public AuthenticationServiceException (string message, int code, string source) : base (message)
        {
            Code = code;
            Source = source;
        }

        public int Code
        {
            get;
        }
    }
}
using System;
using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Sign;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Api.Authentication.Services
{
    public class SignService : ISignService
    {
        private readonly ILogger<SignService> _logger;
        private readonly IDatabaseAccessService _databaseAccessService;

        public SignService (ILogger<SignService> logger, IDatabaseAccessService databaseAccessService)
        {
            _logger = logger;
            _databaseAccessService = databaseAccessService;
        }

        // TODO: reduce db calls, we are hitting it 3x!!
        public bool SignUp (string reqId, SignUpRequest req)
        {
            try
            {
                _logger.LogInformation ($"{nameof(SignUp)} - Invoked. (Request ID: {reqId})");

                InputValidationHelpers.ValidateEmail (req.Email);
                InputValidationHelpers.ValidateUsername (req.Username);
                InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements (req.Password);

                var emailExists = _databaseAccessService.GetUserByEmail (req.Email) != null;
                var usernameExists = _databaseAccessService.GetUserByUsername (req.Username) != null;

                // TODO: better error response than this
                var errorSource = emailExists ?
                    usernameExists ?
                    "email, username" :
                    "email" :
                    usernameExists ?
                    "username" :
                    null;

                if (errorSource != null)
                {
                    throw new AuthenticationServiceException ("User already exists", 4000, errorSource);
                }

                var userId = Guid.NewGuid ().ToString ();
                var passwordHash = BCrypt.Net.BCrypt.HashPassword (req.Password);

                _databaseAccessService.CreateUser (userId, req.Email, req.Username, passwordHash);

                // TODO: send email verification

                return true;
            }
            catch (AuthenticationServiceException e)
            {
                LogError (e.Message, nameof (SignUp), reqId);
                throw;
            }
            catch (Exception e)
            {
                LogError (e.Message, nameof (SignUp), reqId);
                throw new AuthenticationServiceException (e.Message, 5000, "Sign up");
            }
        }

        public bool SignIn (string reqId, SignInRequest req)
        {
            // TODO: Log start of method

            //ValidateEmail(req.Email);
            //ValidatePassword(req.Password);

            // var user = get user from db here!!!
            //var isPasswordValid = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);

            throw new NotImplementedException ();
        }

        public bool SignOut (string reqId)
        {
            throw new NotImplementedException ();
        }

        private void LogError (string message, string method, string reqId)
        {
            _logger.LogError ($"${method} failed (Request ID: {reqId}) with error message: {message}");
        }
    }
}
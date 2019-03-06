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

        public SignService(ILogger<SignService> logger, IDatabaseAccessService databaseAccessService)
        {
            _logger = logger;
            _databaseAccessService = databaseAccessService;
        }

        // TODO: reduce db calls, we are hitting it 3x!!
        public void SignUp(string reqId, SignUpRequest req)
        {
            try
            {
                _logger.LogInformation($"{nameof(SignUp)} - Invoked. (Request ID: {reqId})");

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidateUsername(req.Username);
                InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements(req.Password);

                var emailExists = _databaseAccessService.GetUserByEmail(req.Email) != null;
                var usernameExists = _databaseAccessService.GetUserByUsername(req.Username) != null;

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
                    throw new AuthenticationServiceException("User already exists", 4000, errorSource);
                }

                var userId = Guid.NewGuid().ToString();
                var passwordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);

                _databaseAccessService.CreateUser(userId, req.Email, req.Username, passwordHash);

                // TODO: send email verification
            }
            catch (AuthenticationServiceException e)
            {
                LogError(e.Message, nameof(SignUp), reqId);
                throw;
            }
            catch (Exception e)
            {
                LogError(e.Message, nameof(SignUp), reqId);
                throw new Exception("An unexpected error occurred");
            }
        }

        public void SignIn(string reqId, SignInRequest req)
        {
            try
            {
                _logger.LogInformation($"{nameof(SignIn)} - Invoked. (Request ID: {reqId})");

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements(req.Password);

                var user = _databaseAccessService.GetUserByEmail(req.Email);

                if (user == null)
                {
                    throw new AuthenticationServiceException("Incorrect username or password", 4000, "sign in");
                }

                if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                {
                    var maxFailedAttempts = 5; // TODO: move to config
                    var newFailedAttempts = user.FailedConsecutiveSignInAttempts + 1;

                    // TODO: log

                    // TODO: increment failed attempts

                    if(newFailedAttempts >= maxFailedAttempts)
                    {
                        // TODO: lock user 
                    }

                    throw new AuthenticationServiceException("Incorrect username or password", 4000, "sign in");
                }

                if (!user.IsActive)
                {
                    throw new AuthenticationServiceException("User is deactivated", 4000, "sign in");
                }

                if (user.IsLockedOut)
                {
                    throw new AuthenticationServiceException("User is locked out", 4000, "sign in");
                }

                if (!user.IsEmailVerified)
                {
                    throw new AuthenticationServiceException("Email not verified", 4000, "sign in");
                }

                // user has successfully signed in at this point

                if (user.FailedConsecutiveSignInAttempts > 0)
                {
                    // TODO: reset failed signins to 0
                }

                // TODO: set last sign in
            }
            catch (AuthenticationServiceException e)
            {
                LogError(e.Message, nameof(SignIn), reqId);
                throw;
            }
            catch (Exception e)
            {
                LogError(e.Message, nameof(SignIn), reqId);
                throw new Exception("An unexpected error occurred");
            }
        }

        public void SignOut(string reqId)
        {
            throw new NotImplementedException();
        }

        private void LogError(string message, string method, string reqId)
        {
            _logger.LogError($"${method} failed(Request ID: {reqId}) with error message: {message}");
        }
    }
}
using System;
using Api.Authentication.Helpers;
using Api.Authentication.Models.Configuration;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Sign;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Authentication.Services
{
    public class SignService : ISignService
    {
        private readonly AuthenticationServiceSettings _authenticationServiceSettings;
        private readonly ILogger<SignService> _logger;
        private readonly IDatabaseAccessService _databaseAccessService;
        private readonly ITokenService _tokenService;

        public SignService(
            IOptions<AuthenticationServiceSettings> options,
            ILogger<SignService> logger,
            IDatabaseAccessService databaseAccessService,
            ITokenService tokenService)
        {
            _authenticationServiceSettings = options.Value;
            _logger = logger;
            _databaseAccessService = databaseAccessService;
            _tokenService = tokenService;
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

        public SignInResponse SignIn(string reqId, SignInRequest req)
        {
            try
            {
                _logger.LogInformation($"{nameof(SignIn)} - Invoked. (Request ID: {reqId})");

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements(req.Password);

                /*
                var user = _databaseAccessService.GetUserByEmail(req.Email);

                if (user == null)
                {
                    throw new AuthenticationServiceException("Incorrect username or password", 4000, "sign in");
                }

                if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                {
                    _logger.LogInformation($"Incorrect password.");

                    var newFailedAttempts = user.FailedConsecutiveSignInAttempts + 1;
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(user.Id, newFailedAttempts);

                    if (newFailedAttempts >= _authenticationServiceSettings.MaxFailedSignInAttempts)
                    {
                        _databaseAccessService.SetUserIsLockedOut(user.Id, true);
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


                // TODO: create jwt here

                if (user.FailedConsecutiveSignInAttempts > 0)
                {
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(user.Id, 0);
                }

                _databaseAccessService.SetUserLastSignInUtc(user.Id, DateTime.UtcNow);
    */
                var tokenPayload = new TokenPayload(
                    _authenticationServiceSettings.AccessTokenLifetimeInSeconds,
                    req.Email);

                var token = _tokenService.CreateToken(tokenPayload);

                return new SignInResponse(token);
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
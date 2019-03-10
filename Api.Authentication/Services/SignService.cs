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
        private readonly ILogger<SignService> _logger;
        private readonly AuthenticationServiceSettings _authenticationServiceSettings;
        private readonly IDatabaseAccessService _databaseAccessService;
        private readonly IAccessTokenService _accessTokenService;
        private readonly IHashService _hashService;

        public SignService(
            ILogger<SignService> logger,
            IOptions<AuthenticationServiceSettings> options,
            IDatabaseAccessService databaseAccessService,
            IAccessTokenService accessTokenService,
            IHashService hashService)
        {
            _logger = logger;
            _authenticationServiceSettings = options.Value;
            _databaseAccessService = databaseAccessService;
            _accessTokenService = accessTokenService;
            _hashService = hashService;
        }

        // TODO: reduce db calls, we are hitting it 3x!!
        public void SignUp(SignUpRequest req)
        {
            try
            {
                _logger.LogInformation("Sign up request - email: {email}, username: {username}", req.Email, req.Username);

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidateUsername(req.Username);
                InputValidationHelpers.ValidatePasswordWithComplexityRequirements(req.Password);

                var emailExists = _databaseAccessService.GetUserByEmail(req.Email) != null;
                var usernameExists = _databaseAccessService.GetUserByUsername(req.Username) != null;

                var existingCredentials = emailExists ? usernameExists ? "Email and username" : "Email" : usernameExists ? "Username" : null;
                if (existingCredentials != null)
                {
                    throw new AuthenticationServiceException($"{existingCredentials} already in use", 4000, "sign up");
                }

                var userId = Guid.NewGuid().ToString();
                var passwordHash = _hashService.CreateHash(req.Password);

                _databaseAccessService.CreateUser(userId, req.Email, req.Username, passwordHash);

                _logger.LogInformation("User created - userId: {userId}", userId);

                // TODO: send email verification

                _logger.LogInformation("Sign up successful");

            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Sign up failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Sign up failed with error: {errorMessage}", e.Message);
                throw new Exception("An unexpected error occurred");
            }
        }

        public SignInResponse SignIn(SignInRequest req)
        {
            try
            {
                _logger.LogInformation("Sign in request - email: {email}", req.Email);

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements(req.Password);

                var user = _databaseAccessService.GetUserByEmail(req.Email);

                if (user == null)
                {
                    _logger.LogInformation("Incorrect email");
                    throw new AuthenticationServiceException("Incorrect email or password", 4000, "sign in");
                }

                if (!_hashService.CompareHash(req.Password, user.PasswordHash))
                {
                    _logger.LogInformation("Incorrect password");

                    var newFailedAttempts = user.FailedConsecutiveSignInAttempts + 1;
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(user.Id, newFailedAttempts);

                    if (newFailedAttempts >= _authenticationServiceSettings.MaxFailedSignInAttempts)
                    {
                        _databaseAccessService.SetUserIsLockedOut(user.Id, true);
                    }

                    throw new AuthenticationServiceException("Incorrect email or password", 4000, "sign in");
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

                var token = _accessTokenService.CreateToken(user.Id);

                if (user.FailedConsecutiveSignInAttempts > 0)
                {
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(user.Id, 0);
                }

                _databaseAccessService.SetUserLastSignInUtc(user.Id, DateTime.UtcNow);

                _logger.LogInformation("Sign in successful");

                return new SignInResponse(token);
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Sign in failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Sign in failed with error: {errorMessage}", e.Message);
                throw new Exception("An unexpected error occurred");
            }
        }

        public void SignOut()
        {
            try
            {
                _logger.LogInformation("Sign out request");

                // TODO:

                _logger.LogInformation("Sign out successful");
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Sign out failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Sign out failed with error: {errorMessage}", e.Message);
                throw new Exception("An unexpected error occurred");
            }
        }
    }
}
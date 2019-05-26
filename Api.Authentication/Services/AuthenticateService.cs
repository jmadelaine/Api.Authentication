using System;
using Api.Authentication.Helpers;
using Api.Authentication.Models.Configuration;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Authenticate;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Authentication.Services
{
    public class AuthenticateService : IAuthenticateService
    {
        private readonly ILogger<AuthenticateService> _logger;
        private readonly AuthenticationServiceSettings _authenticationServiceSettings;
        private readonly IDatabaseAccessService _databaseAccessService;
        private readonly ITokenService _tokenService;
        private readonly IHashService _hashService;

        public AuthenticateService(
            ILogger<AuthenticateService> logger,
            IOptions<AuthenticationServiceSettings> options,
            IDatabaseAccessService databaseAccessService,
            ITokenService tokenService,
            IHashService hashService)
        {
            _logger = logger;
            _authenticationServiceSettings = options.Value;
            _databaseAccessService = databaseAccessService;
            _tokenService = tokenService;
            _hashService = hashService;
        }

        // TODO: reduce db calls, we are hitting it 3x!!
        public void SignUp(SignUpRequest req)
        {
            try
            {
                _logger.LogInformation(
                    "Sign up request - email: {email}, username: {username}",
                    req.Email,
                    req.Username);

                if (req == null)
                {
                    throw new ArgumentNullException(nameof(req));
                }

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidateUsername(req.Username);
                InputValidationHelpers.ValidatePasswordWithComplexityRequirements(req.Password);

                var emailExists = _databaseAccessService.GetUserByEmail(req.Email) != null;
                var usernameExists = _databaseAccessService.GetUserByUsername(req.Username) != null;

                var existingCredentialsErrorMessage =
                    emailExists
                        ? usernameExists
                            ? "Email and username"
                            : "Email"
                        : usernameExists
                            ? "Username"
                            : null;

                if (existingCredentialsErrorMessage != null)
                {
                    throw new AuthenticationServiceException(
                        $"{existingCredentialsErrorMessage} already in use",
                        4000,
                        "sign up");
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
                throw new AuthenticationServiceException(
                    $"Sign up failed with error: An unexpected error occurred",
                    5000,
                    "sign up");
            }
        }

        public AuthenticateResponse SignInWithCredentials(SignInCredentialsRequest req)
        {
            try
            {
                _logger.LogInformation("Sign in request - email: {email}", req.Email);

                if (req == null)
                {
                    throw new ArgumentNullException(nameof(req));
                }

                InputValidationHelpers.ValidateEmail(req.Email);
                InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements(req.Password);

                var user = _databaseAccessService.GetUserByEmail(req.Email);

                if (user == null)
                {
                    _logger.LogInformation("Incorrect email");
                    throw new AuthenticationServiceException(
                        "Incorrect email or password",
                        4000,
                        "sign in");
                }

                if (!_hashService.CompareHash(req.Password, user.PasswordHash))
                {
                    _logger.LogInformation("Incorrect password");

                    var newFailedAttempts = user.FailedConsecutiveSignInAttempts + 1;
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(
                        user.Id,
                        newFailedAttempts);

                    if (newFailedAttempts >= _authenticationServiceSettings.MaxFailedSignInAttempts)
                    {
                        _databaseAccessService.SetUserIsLockedOut(user.Id, true);
                    }

                    throw new AuthenticationServiceException(
                        "Incorrect email or password",
                        4000,
                        "sign in");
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

                var accessToken = _tokenService.CreateAccessToken(user.Id);
                var refreshToken = _tokenService.CreateRefreshToken(user.Id);

                if (user.FailedConsecutiveSignInAttempts > 0)
                {
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(user.Id, 0);
                }

                _databaseAccessService.SetUserLastSignInUtc(user.Id, DateTime.UtcNow);

                // TODO: New login, so remove refreshToken from tokenStore
                // and replace with new refreshToken

                _logger.LogInformation("Sign in successful");

                return new AuthenticateResponse(accessToken, refreshToken);
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Sign in failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Sign up failed with error: {errorMessage}", e.Message);
                throw new AuthenticationServiceException(
                    $"Sign in failed with error: An unexpected error occurred",
                    5000,
                    "sign in");
            }
        }

        public AuthenticateResponse SignInWithToken(SignInTokenRequest req)
        {
            try
            {
                _logger.LogInformation("Sign in with token request");

                if (req == null)
                {
                    throw new ArgumentNullException(nameof(req));
                }

                if (!_tokenService.TryParseRefreshToken(req.RefreshToken, out var refreshToken)
                    || !_tokenService.VerifyRefreshToken(refreshToken))
                {
                    throw new AuthenticationServiceException("Invalid refresh token", 4000, "sign in with token");
                }

                if (refreshToken.UserId == null)
                {
                    _logger.LogInformation("User ID not found in refresh token");
                    throw new AuthenticationServiceException("Invalid credentials", 4000, "sign in with token");
                }

                var user = _databaseAccessService.GetUserById(refreshToken.UserId);

                if (user == null)
                {
                    _logger.LogInformation("User not found with id: {id}", refreshToken.UserId);
                    throw new AuthenticationServiceException("Invalid credentials", 4000, "sign in with token");
                }

                if (!user.IsActive)
                {
                    throw new AuthenticationServiceException("User is deactivated", 4000, "sign in with token");
                }

                if (user.IsLockedOut)
                {
                    throw new AuthenticationServiceException("User is locked out", 4000, "sign in with token");
                }

                if (!user.IsEmailVerified)
                {
                    throw new AuthenticationServiceException("Email not verified", 4000, "sign in with token");
                }

                var accessToken = _tokenService.CreateAccessToken(user.Id);
                var newRefreshToken = _tokenService.CreateRefreshToken(user.Id);

                if (user.FailedConsecutiveSignInAttempts > 0)
                {
                    _databaseAccessService.SetUserFailedConsecutiveSignInAttempts(user.Id, 0);
                }

                _databaseAccessService.SetUserLastSignInUtc(user.Id, DateTime.UtcNow);

                // TODO: New login, so remove refreshToken from tokenStore
                // and replace with new refreshToken

                _logger.LogInformation("Sign in with token successful");

                return new AuthenticateResponse(accessToken, newRefreshToken);
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Sign in with token failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Sign in failed with error: {errorMessage}", e.Message);
                throw new AuthenticationServiceException(
                    $"Sign in failed with error: An unexpected error occurred",
                    5000,
                    "sign in");
            }
        }

        //// When signing out, we should remove refreshToken from tokenStore
        //public void SignOut()
        //{
        //    try
        //    {
        //        _logger.LogInformation("Sign out request");

        //        // TODO:

        //        _logger.LogInformation("Sign out successful");
        //    }
        //    catch (AuthenticationServiceException e)
        //    {
        //        _logger.LogError("Sign out failed with error: {errorMessage}", e.Message);
        //        throw;
        //    }
        //    catch (Exception e)
        //    {
        //        _logger.LogError("Sign out failed with error: {errorMessage}", e.Message);
        //        throw new Exception("An unexpected error occurred");
        //    }
        //}
    }
}
using System;
using Api.Authentication.Helpers;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Models.Password;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Api.Authentication.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly ILogger<PasswordService> _logger;
        private readonly IDatabaseAccessService _databaseAccessService;
        private readonly ITokenService _tokenService;
        private readonly IHashService _hashService;

        public PasswordService(
            ILogger<PasswordService> logger,
            IDatabaseAccessService databaseAccessService,
            ITokenService tokenService,
            IHashService hashService)
        {
            _logger = logger;
            _databaseAccessService = databaseAccessService;
            _tokenService = tokenService;
            _hashService = hashService;
        }

        public void Change(PasswordChangeRequest req)
        {
            InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements(req.OldPassword);
            InputValidationHelpers.ValidatePasswordWithComplexityRequirements(req.NewPassword);

            // TODO: 

            throw new NotImplementedException();
        }

        public void Reset(PasswordResetRequest req)
        {
            try
            {
                _logger.LogInformation("Reset password request");

                InputValidationHelpers.ValidateTokenPresent(req.ResetToken);
                InputValidationHelpers.ValidatePasswordWithComplexityRequirements(req.NewPassword);

                if (!_tokenService.TryParsePasswordResetToken(req.ResetToken, out var resetToken)
                    || !_tokenService.VerifyPasswordResetToken(resetToken))
                {
                    throw new AuthenticationServiceException("Invalid password reset token", 4000, "reset password");
                }

                if (resetToken.UserEmail == null)
                {
                    _logger.LogInformation("User email not found in password reset token");
                    throw new AuthenticationServiceException("Invalid password reset token", 4000, "reset password");
                }

                var user = _databaseAccessService.GetUserByEmail(resetToken.UserEmail);

                if (user == null)
                {
                    _logger.LogInformation("User not found with email: {email}", resetToken.UserEmail);
                    throw new AuthenticationServiceException("Invalid user email", 4000, "reset password");
                }

                if (!_hashService.CompareHash(resetToken.ToString(), user.PasswordResetHash))
                {
                    throw new AuthenticationServiceException("Invalid password reset token", 4000, "reset password");
                }

                _databaseAccessService.SetUserPasswordHash(
                    user.Id,
                    _hashService.CreateHash(req.NewPassword));

                _databaseAccessService.SetUserPasswordResetHash(user.Id, string.Empty);

                // TODO: send email confirming password has been reset

                _logger.LogInformation("Password reset successful");
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Reset password failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Reset password failed with error: {errorMessage}", e.Message);
                throw new AuthenticationServiceException(
                    $"Reset password failed with error: An unexpected error occurred",
                    5000,
                    "reset password");
            }
        }

        public void ValidateResetToken(ValidatePasswordResetTokenRequest req)
        {
            try
            {
                _logger.LogInformation("Validate password reset token request");

                InputValidationHelpers.ValidateTokenPresent(req.ResetToken);

                if (!_tokenService.TryParsePasswordResetToken(req.ResetToken, out var resetToken)
                    || !_tokenService.VerifyPasswordResetToken(resetToken))
                {
                    throw new AuthenticationServiceException("Invalid password reset token", 4000, "validate password reset token");
                }

                if (resetToken.UserEmail == null)
                {
                    _logger.LogInformation("User email not found in password reset token");
                    throw new AuthenticationServiceException("Invalid password reset token", 4000, "validate password reset token");
                }

                var user = _databaseAccessService.GetUserByEmail(resetToken.UserEmail);

                if (user == null)
                {
                    _logger.LogInformation("User not found with email: {email}", resetToken.UserEmail);
                    throw new AuthenticationServiceException("Invalid user email", 4000, "validate password reset token");
                }

                if (!_hashService.CompareHash(resetToken.ToString(), user.PasswordResetHash))
                {
                    throw new AuthenticationServiceException("Invalid password reset token", 4000, "validate password reset token");
                }
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Validate password reset token failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Validate password reset token failed with error: {errorMessage}", e.Message);
                throw new AuthenticationServiceException(
                    $"Validate password reset token failed with error: An unexpected error occurred",
                    5000,
                    "validate password reset token");
            }
        }

        public void SendResetEmail(SendResetEmailRequest req)
        {
            try
            {
                _logger.LogInformation("Send reset email request - email: {email}", req.Email);

                InputValidationHelpers.ValidateEmail(req.Email);

                var user = _databaseAccessService.GetUserByEmail(req.Email);

                if (user == null)
                {
                    _logger.LogInformation("User with email {email} does not exist", req.Email);
                    return;
                }

                _logger.LogInformation("Found with email {email}", req.Email);

                var passwordResetToken = _tokenService.CreatePasswordResetToken(user.Email);

                // server hashes token and stores hash against user in db
                var passwordResetHash = _hashService.CreateHash(passwordResetToken);
                _databaseAccessService.SetUserPasswordResetHash(user.Id, passwordResetHash);

                _logger.LogInformation("Password reset hash stored against user in database");

                // TODO:
                // server appends token (not hash!) to reset url string
                // server sends email containing reset url
                // server logs email sent
            }
            catch (AuthenticationServiceException e)
            {
                _logger.LogError("Send password reset email failed with error: {errorMessage}", e.Message);
                throw;
            }
            catch (Exception e)
            {
                _logger.LogError("Send password reset email failed with error: {errorMessage}", e.Message);
                throw new AuthenticationServiceException(
                    $"Send password reset email failed with error: An unexpected error occurred",
                    5000,
                    "send password reset email");
            }
        }
    }
}
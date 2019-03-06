using System;
using Api.Authentication.Models.Exceptions;

namespace Api.Authentication.Helpers
{
    public static class InputValidationHelpers
    {
        public static void ValidateEmail (string email)
        {
            if (string.IsNullOrWhiteSpace (email))
            {
                throw new AuthenticationServiceException ($"Value for ${nameof(email)} is null or whitespace", 4000, nameof (email));
            }
        }

        public static void ValidateUsername (string username)
        {
            if (string.IsNullOrWhiteSpace (username))
            {
                throw new AuthenticationServiceException ($"Value for ${nameof(username)} is null or whitespace", 4000, nameof (username));
            }
        }

        public static void ValidateResetTokenPresent (string resetToken)
        {
            if (string.IsNullOrWhiteSpace (resetToken))
            {
                throw new AuthenticationServiceException ($"Value for ${nameof(resetToken)} is null or whitespace", 4000, nameof (resetToken));
            }
        }

        // Deliberately leaves out password complexity requirements as old passwords may not be up to new standards.
        public static void ValidatePasswordWithoutComplexityRequirements (string password)
        {
            if (string.IsNullOrEmpty (password))
            {
                throw new AuthenticationServiceException ($"Value for ${nameof(password)} is null or empty", 4000, nameof (password));
            }
        }

        // Defines password complexity requirements.
        public static void ValidatePasswordWithComplexityRequirements (string password)
        {
            // TODO: here we have logic that determines the requirements when setting a new password
            if (string.IsNullOrEmpty (password))
            {
                throw new AuthenticationServiceException ($"Value for ${nameof(password)} is null or empty", 4000, nameof (password));
            }
        }
    }
}
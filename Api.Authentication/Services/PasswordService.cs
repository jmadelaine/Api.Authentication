using System;
using Api.Authentication.Helpers;
using Api.Authentication.Models.Password;
using Api.Authentication.Services.Interfaces;

namespace Api.Authentication.Services
{
    public class PasswordService : IPasswordService
    {
        public void Change (string reqId, PasswordChangeRequest req)
        {
            InputValidationHelpers.ValidatePasswordWithoutComplexityRequirements (req.OldPassword);
            InputValidationHelpers.ValidatePasswordWithComplexityRequirements (req.NewPassword);

            // TODO: 

            throw new NotImplementedException ();
        }

        public void Reset (string reqId, PasswordResetRequest req)
        {
            InputValidationHelpers.ValidateResetTokenPresent (req.ResetToken);
            InputValidationHelpers.ValidatePasswordWithComplexityRequirements (req.NewPassword);

            // TODO: 

            throw new NotImplementedException ();
        }

        public void SendResetEmail (string reqId, SendResetEmailRequest req)
        {
            InputValidationHelpers.ValidateEmail (req.Email);

            // TODO: 

            throw new NotImplementedException ();
        }
    }
}
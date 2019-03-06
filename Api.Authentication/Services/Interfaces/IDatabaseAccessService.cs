using System;
using Api.Authentication.Models.Database;

namespace Api.Authentication.Services.Interfaces
{
    public interface IDatabaseAccessService
    {
        void CreateUser (string id, string email, string username, string passWordHash);
        User GetUserByEmail (string email);
        User GetUserByUsername (string username);
        void SetUserIsLockedOut (string id, bool isLockedOut);
        void SetUserLastSignIn (string id, DateTime lastSignIn);
        void SetUserFailedConsecutiveSignInAttempts (string id, int failedConsecutiveSignInAttempts);
        void SetUserIsEmailVerified (string id, bool isEmailVerified);
        void SetUserPasswordResetHash (string id, string passwordResetHash);
    }
}
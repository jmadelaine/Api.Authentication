using System;
using Newtonsoft.Json;

namespace Api.Authentication.Models.Database
{
    [JsonObject ("user")]
    public class User
    {
        public User (string id, string email, string username, string passwordHash, string passwordResetHash, bool isEmailVerified, bool isLockedOut, bool isActive, int numberOfFailedConsecutiveSignInAttempts, DateTime? lastSignIn)
        {
            Id = id;
            Email = email;
            Username = username;
            PasswordHash = passwordHash;
            PasswordResetHash = passwordResetHash;
            IsEmailVerified = isEmailVerified;
            IsLockedOut = isLockedOut;
            IsActive = isActive;
            NumberOfFailedConsecutiveSignInAttempts = numberOfFailedConsecutiveSignInAttempts;
            LastSignIn = lastSignIn;
        }

        [JsonProperty ("id")]
        public string Id
        {
            get;
        }

        [JsonProperty ("email")]
        public string Email
        {
            get;
        }

        [JsonProperty ("username")]
        public string Username
        {
            get;
        }

        [JsonProperty ("passwordHash")]
        public string PasswordHash
        {
            get;
        }

        [JsonProperty ("passwordResetHash")]
        public string PasswordResetHash
        {
            get;
        }

        [JsonProperty ("isEmailVerified")]
        public bool IsEmailVerified
        {
            get;
        }

        [JsonProperty ("isLockedOut")]
        public bool IsLockedOut
        {
            get;
        }

        [JsonProperty ("isActive")]
        public bool IsActive
        {
            get;
        }

        [JsonProperty ("failedConsecutiveSignInAttempts")]
        public int NumberOfFailedConsecutiveSignInAttempts
        {
            get;
        }

        [JsonProperty ("lastSignIn")]
        public DateTime? LastSignIn
        {
            get;
        }
    }
}
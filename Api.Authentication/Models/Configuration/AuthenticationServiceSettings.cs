using System;

namespace Api.Authentication.Models.Configuration
{
    public class AuthenticationServiceSettings
    {
        public string TokenIssuer { get; set; } = "My Company";
        public string TokenSubject { get; set; } = null;
        public string TokenAudience { get; set; } = "My Platform";
        public TimeSpan AccessTokenExpirationTime { get; set; } = TimeSpan.FromMinutes(5);
        public TimeSpan RefreshTokenExpirationTime { get; set; } = TimeSpan.FromDays(30);
        public TimeSpan PasswordResetTokenExpirationTime { get; set; } = TimeSpan.FromHours(24);
        public TimeSpan TokenNotBefore { get; set; } = TimeSpan.FromMinutes(-5);
        public int MaxFailedSignInAttempts { get; set; } = 5;
    }
}

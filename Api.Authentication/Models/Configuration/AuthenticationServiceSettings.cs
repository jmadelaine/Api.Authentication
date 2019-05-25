using System;

namespace Api.Authentication.Models.Configuration
{
    public class AuthenticationServiceSettings
    {
        public TimeSpan AccessTokenLifetime { get; set; } = TimeSpan.FromMinutes(5);
        public TimeSpan RefreshTokenLifetime { get; set; } = TimeSpan.FromDays(30);
        public int MaxFailedSignInAttempts { get; set; } = 5;
    }
}

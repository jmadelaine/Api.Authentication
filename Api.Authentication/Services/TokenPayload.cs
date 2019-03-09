using Newtonsoft.Json;
using System;

namespace Api.Authentication.Services
{
    [JsonObject("tokenPayload")]
    public class TokenPayload
    {
        public TokenPayload(int lifetimeInSeconds, string email)
        {
            var minLifetimeInSeconds = 60;
            var now = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

            Issuer = "self";
            Subject = "";
            Audience = "";
            Expiry =
                lifetimeInSeconds > minLifetimeInSeconds ?
                now + lifetimeInSeconds :
                now + minLifetimeInSeconds;
            NotBefore = now - 60;
            IssuedAt = now;
            JwtId = "";
            Email = email;
        }

        [JsonProperty("iss")]
        public string Issuer { get; }

        [JsonProperty("sub")]
        public string Subject { get; }

        [JsonProperty("aud")]
        public string Audience { get; }

        [JsonProperty("exp")]
        public int Expiry { get; }

        [JsonProperty("nbf")]
        public int NotBefore { get; }

        [JsonProperty("iat")]
        public int IssuedAt { get; }

        [JsonProperty("jti")]
        public string JwtId { get; }

        [JsonProperty("email")]
        public string Email { get; }
    }
}
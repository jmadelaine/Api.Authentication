using System;

namespace Api.Authentication.Models.Tokens
{
    public class RefreshToken : IRefreshToken
    {
        public RefreshToken(
            string header,
            string payload,
            string signature,
            string algorithm,
            string tokenType,
            string issuer,
            string subject,
            string audience,
            DateTime? expirationTime,
            DateTime? notBefore,
            DateTime? issuedAt,
            string jwtId,
            string userId
            )
        {
            Header = header;
            Payload = payload;
            Signature = signature;
            Algorithm = algorithm;
            TokenType = tokenType;
            Issuer = issuer;
            Subject = subject;
            Audience = audience;
            ExpirationTime = expirationTime;
            NotBefore = notBefore;
            IssuedAt = issuedAt;
            JwtId = jwtId;
            UserId = userId;
        }

        public string Header { get; }
        public string Payload { get; }
        public string Signature { get; }
        public string Algorithm { get; }
        public string TokenType { get; }
        public string Issuer { get; }
        public string Subject { get; }
        public string Audience { get; }
        public DateTime? ExpirationTime { get; }
        public DateTime? NotBefore { get; }
        public DateTime? IssuedAt { get; }
        public string JwtId { get; }
        public string UserId { get; }

        public override string ToString()
        {
            return $"{Header}.{Payload}.{Signature}";
        }
    }
}
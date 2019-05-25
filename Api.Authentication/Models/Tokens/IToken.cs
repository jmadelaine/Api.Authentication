using System;

namespace Api.Authentication.Models.Tokens
{
    public interface IToken
    {
        string Header { get; }
        string Payload { get; }
        string Signature { get; }
        string Algorithm { get; }
        string TokenType { get; }
        string Issuer { get; }
        string Subject { get; }
        string Audience { get; }
        DateTime? ExpirationTime { get; }
        DateTime? NotBefore { get; }
        DateTime? IssuedAt { get; }
        string JwtId { get; }
    }
}
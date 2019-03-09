using Newtonsoft.Json;

namespace Api.Authentication.Services
{
    [JsonObject("tokenHeader")]
    public class TokenHeader
    {
        public TokenHeader(string algorithm, string tokenType)
        {
            Algorithm = algorithm;
            TokenType = tokenType;
        }

        [JsonProperty("alg")]
        public string Algorithm { get; }

        [JsonProperty("typ")]
        public string TokenType { get; }
    }
}
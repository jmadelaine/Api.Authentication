using Newtonsoft.Json;

namespace Api.Authentication.Models.AccessToken
{
    [JsonObject("accessTokenHeader")]
    public class AccessTokenHeader
    {
        public AccessTokenHeader(string algorithm, string tokenType)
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
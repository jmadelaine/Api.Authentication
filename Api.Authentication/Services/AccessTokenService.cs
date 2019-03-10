using Api.Authentication.Models.AccessToken;
using Api.Authentication.Models.Configuration;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Security.Cryptography;
using System.Text;

namespace Api.Authentication.Services
{
    public class AccessTokenService : IAccessTokenService
    {
        private static readonly string _privateKey = @"MIICXQIBAAKBgQCWPEh0ZkIqTjw1oFVzn1/ryX5FGHkDqxgPH6iikqBDjMnrYJcexN8/bzWhuUk4Sqfv+v6gw6GW+uvzzggKk1MjyafGHsuK83mzopO4EG3tkumVLuWuiqT+Oi3US8T8YKxeZZNjjJaWuJtUwkN6Q/aypRF137yptLKGutrxWXjeuQIDAQABAoGBAJXe+WC1Clhtx36vvc8kNGphjYecTEyuh8e+i1ny79GzR1N5/geB2jvL0zLMRhDT2Qh72TvDLRYSpwOGi1sRcSN1jMDKoDTz1Fi5uFQ5+joluCF1xKG5hpFn1jZrLp/rsjOO8odF28jpO2AwI+mJzzBrMMbotIMKonbywDQUL9/JAkEA+gfdXVY5G81shz8tcV/Iyg5k9pljYwDx2hR3BdyxTjMQeeGBB2NSRc5irkHdPnkd/8orvWLsM2Dbu5ysgV8gUwJBAJnSfaH24jrAIM2fhvR8argSjTXKp6aSGF0X5Bu7OCZ5hs2nQb2VAgDGSIvbe89FY7y2jrUw8pTuRBB/xHB100MCQQCxLWuPXa9gZUSX3owsQA0AKg0ftnh4Ss4XlNL3I3m9iXAOfl85xgciEmtZQrEuOROqFDDEptnsWqG7I/4WOzujAkA727R19Zvdnuxk+AJNW6kvzlBTMXSCFnISr/xdakKUflAd8Utc2gJ4iLCsdBG++9KvGh94lP6hRAMKpJ2t4bv/AkBdzTNfd5l2K6DTaJZFXu2C7bCzgrp6jCLBGomi788kx6YXngTSgmV/OY1Imb8L8EfyM6DtZtZmJ0hCd57o/c8e";
        private static readonly string _publicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCWPEh0ZkIqTjw1oFVzn1/ryX5FGHkDqxgPH6iikqBDjMnrYJcexN8/bzWhuUk4Sqfv+v6gw6GW+uvzzggKk1MjyafGHsuK83mzopO4EG3tkumVLuWuiqT+Oi3US8T8YKxeZZNjjJaWuJtUwkN6Q/aypRF137yptLKGutrxWXjeuQIDAQAB";
        private readonly AuthenticationServiceSettings _authenticationServiceSettings;

        public AccessTokenService(IOptions<AuthenticationServiceSettings> options)
        {
            _authenticationServiceSettings = options.Value;
        }

        public string CreateToken(string userId)
        {
            var payload = new AccessTokenPayload(
                _authenticationServiceSettings.AccessTokenLifetimeInSeconds,
                userId);

            var headerString = GetBase64EncodedTokenSegment(new AccessTokenHeader("RS256", "JWT"));
            var payloadString = GetBase64EncodedTokenSegment(payload);
            var signatureString = GetSignatureString(headerString, payloadString);

            var token = $"{headerString}.{payloadString}.{signatureString}";

            TryDecodeToken(token, out AccessTokenPayload payloadData);

            return token;
        }

        public static bool TryValidateToken(string token, out AccessTokenPayload payload)
        {
            var now = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

            if (TryDecodeToken(token, out AccessTokenPayload decodedPayload))
            {
                if (decodedPayload.Expiry > now)
                {
                    payload = decodedPayload;
                    return true;
                }
            }

            payload = null;
            return false;
        }

        public static bool TryDecodeToken(string token, out AccessTokenPayload payload)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("invalid token");
            }

            var tokenSegments = token.Split('.');
            if (tokenSegments.Length != 3)
            {
                throw new Exception("invalid token");
            }

            var headerAndPayloadHash = ComputeEncodedHeaderAndPayloadHash(tokenSegments[0], tokenSegments[1]);
            var rsaDeformatter = GetRsaSignatureDeformatter(_publicKey);

            var signatureBytes = Base64UrlDecode(tokenSegments[2]);
            if (rsaDeformatter.VerifySignature(headerAndPayloadHash, signatureBytes))
            {
                var payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(tokenSegments[1]));
                payload = JsonConvert.DeserializeObject<AccessTokenPayload>(payloadJson);
                return true;
            }

            payload = null;
            return false;
        }

        private static RSAPKCS1SignatureDeformatter GetRsaSignatureDeformatter(string publicKey)
        {
            var publicKeyBytes = Convert.FromBase64String(publicKey);
            var rsaKeyParameters = (RsaKeyParameters)PublicKeyFactory.CreateKey(publicKeyBytes);
            var rsaParameters = new RSAParameters
            {
                Modulus = rsaKeyParameters.Modulus.ToByteArrayUnsigned(),
                Exponent = rsaKeyParameters.Exponent.ToByteArrayUnsigned()
            };

            var rsa = RSA.Create();
            rsa.ImportParameters(rsaParameters);

            var rsaDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
            rsaDeformatter.SetHashAlgorithm("SHA256");
            return rsaDeformatter;
        }

        private static byte[] ComputeEncodedHeaderAndPayloadHash(string encodedHeader, string encodedPayload)
        {
            var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes($"{encodedHeader}.{encodedPayload}"));
        }

        private static string GetSignatureString(string header, string payload)
        {
            byte[] bytesToSign = Encoding.UTF8.GetBytes($"{header}.{payload}");
            byte[] keyBytes = Convert.FromBase64String(_privateKey);

            var privKeyObj = Asn1Object.FromByteArray(keyBytes);
            var privStruct = RsaPrivateKeyStructure.GetInstance((Asn1Sequence)privKeyObj);

            ISigner sig = SignerUtilities.GetSigner("SHA256withRSA");

            sig.Init(true, new RsaKeyParameters(true, privStruct.Modulus, privStruct.PrivateExponent));

            sig.BlockUpdate(bytesToSign, 0, bytesToSign.Length);
            byte[] signatureBytes = sig.GenerateSignature();
            return Base64UrlEncode(signatureBytes);
        }

        private static string GetBase64EncodedTokenSegment(object data)
        {
            var bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(data, Formatting.None));
            return Base64UrlEncode(bytes);
        }

        private static string Base64UrlEncode(byte[] input)
        {
            var output = Convert.ToBase64String(input);
            output = output.Split('=')[0]; // Remove any trailing '='s
            output = output.Replace('+', '-'); // 62nd char of encoding
            output = output.Replace('/', '_'); // 63rd char of encoding
            return output;
        }

        private static byte[] Base64UrlDecode(string input)
        {
            var output = input;
            output = output.Replace('-', '+'); // 62nd char of encoding
            output = output.Replace('_', '/'); // 63rd char of encoding
            switch (output.Length % 4) // Pad with trailing '='s
            {
                case 0: break; // No pad chars in this case
                case 1: output += "==="; break; // Three pad chars
                case 2: output += "=="; break; // Two pad chars
                case 3: output += "="; break; // One pad char
                default: throw new InvalidParameterException("Illegal base64url string!");
            }
            var converted = Convert.FromBase64String(output); // Standard base64 decoder
            return converted;
        }
    }
}
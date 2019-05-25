using Api.Authentication.Extensions;
using Api.Authentication.Models.Configuration;
using Api.Authentication.Models.Tokens;
using Api.Authentication.Services.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    public class TokenService : ITokenService
    {
        private static readonly string _accessTokenPrivateKey = "MIICXQIBAAKBgQCWPEh0ZkIqTjw1oFVzn1/ryX5FGHkDqxgPH6iikqBDjMnrYJcexN8/bzWhuUk4Sqfv+v6gw6GW+uvzzggKk1MjyafGHsuK83mzopO4EG3tkumVLuWuiqT+Oi3US8T8YKxeZZNjjJaWuJtUwkN6Q/aypRF137yptLKGutrxWXjeuQIDAQABAoGBAJXe+WC1Clhtx36vvc8kNGphjYecTEyuh8e+i1ny79GzR1N5/geB2jvL0zLMRhDT2Qh72TvDLRYSpwOGi1sRcSN1jMDKoDTz1Fi5uFQ5+joluCF1xKG5hpFn1jZrLp/rsjOO8odF28jpO2AwI+mJzzBrMMbotIMKonbywDQUL9/JAkEA+gfdXVY5G81shz8tcV/Iyg5k9pljYwDx2hR3BdyxTjMQeeGBB2NSRc5irkHdPnkd/8orvWLsM2Dbu5ysgV8gUwJBAJnSfaH24jrAIM2fhvR8argSjTXKp6aSGF0X5Bu7OCZ5hs2nQb2VAgDGSIvbe89FY7y2jrUw8pTuRBB/xHB100MCQQCxLWuPXa9gZUSX3owsQA0AKg0ftnh4Ss4XlNL3I3m9iXAOfl85xgciEmtZQrEuOROqFDDEptnsWqG7I/4WOzujAkA727R19Zvdnuxk+AJNW6kvzlBTMXSCFnISr/xdakKUflAd8Utc2gJ4iLCsdBG++9KvGh94lP6hRAMKpJ2t4bv/AkBdzTNfd5l2K6DTaJZFXu2C7bCzgrp6jCLBGomi788kx6YXngTSgmV/OY1Imb8L8EfyM6DtZtZmJ0hCd57o/c8e";
        private static readonly string _accessTokenPublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCWPEh0ZkIqTjw1oFVzn1/ryX5FGHkDqxgPH6iikqBDjMnrYJcexN8/bzWhuUk4Sqfv+v6gw6GW+uvzzggKk1MjyafGHsuK83mzopO4EG3tkumVLuWuiqT+Oi3US8T8YKxeZZNjjJaWuJtUwkN6Q/aypRF137yptLKGutrxWXjeuQIDAQAB";

        private static readonly string _refreshTokenPrivateKey = "MIICXAIBAAKBgQCVemLRyp9iWiNefAwu2qyBMWdSh/OgJ7Yidkn7qF9+VGcE5V4kC3OrquPPeYyoVJ49Ck44m7EPGGRuObSKIUM4zzGByGfonZYMU9NHLUmt1h0sevrkeuoG49CEXwXS9FJWEvi+ErEjn43560u5u4MXPE/BUZN7jjFvP1ZTfHo8ewIDAQABAoGAKmzvKU5SSI7+5O1eY9oLBiwogEM4AafjyQo722Khn/CCwN/9BUv+y6WYPSXpp0lFFFwdcXG3Imqw7pwQQvhH5KNcpjC6fD8X/ekor1a4noilxX1mPSKxVgoJrnQyneDTp3bD6HSMhqCBka5P5mtSLN1FseSMpZ6DRkmtwLABU7ECQQDWnNeRvpzMmoL8l4KRo4yQ0hvH3hTXVNyxkSWCK8uOC5ucIxWfqODXarPxDan2hToEBovUr5kCQ7HPhAss/+lzAkEAsk3uR1UYpwRNotZpoYa0yhXXzWOnc+4BupIpAstiZHPIkLCJdpVTfUCSUiMFhunn2i7EvY296/5oy/1azA6+2QJBAIQOAj818LmdIZhXigoffrDl+B4lsuFE4H+KdnAAjsIatmd+1yFlAuTKTWq4I6sDE03C0WvPmPDhwpmUAGRyG60CQFIMxo+Quy1wL4G1hRpNcLhl4M6lAxO3/JesVq7whLCRD0R12Gv3P1ot8qdVcl+pF4Yxa1uG9FS61+K3DadFSdECQENsiB5zvl8U3t4WIJxjkXptiET5hW1hrvGL6iC1CAX+5Du4gOJ41DHBpzmj9n5AHK/zuPAHPEYtGNZlkgNL2NY=";
        private static readonly string _refreshTokenPublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCVemLRyp9iWiNefAwu2qyBMWdSh/OgJ7Yidkn7qF9+VGcE5V4kC3OrquPPeYyoVJ49Ck44m7EPGGRuObSKIUM4zzGByGfonZYMU9NHLUmt1h0sevrkeuoG49CEXwXS9FJWEvi+ErEjn43560u5u4MXPE/BUZN7jjFvP1ZTfHo8ewIDAQAB";

        private readonly AuthenticationServiceSettings _authenticationServiceSettings;

        private const string TokenAlgorithm = "RS256";
        private const string TokenType = "JWT";

        public TokenService(IOptions<AuthenticationServiceSettings> options)
        {
            _authenticationServiceSettings = options.Value;
        }

        public IAccessToken CreateAccessToken(string userId)
        {
            var now = DateTime.UtcNow;

            var algorithm = TokenAlgorithm;
            var tokenType = TokenType;
            var issuer = "My Company";
            var subject = "";
            var audience = "My Platform";
            var expirationTime = now + _authenticationServiceSettings.AccessTokenLifetime;
            var notBefore = now - TimeSpan.FromMinutes(5);
            var issuedAt = now;
            var jwtId = "";

            var headerObj = new
            {
                alg = algorithm,
                typ = tokenType
            };

            var payloadObj = new
            {
                iss = issuer,
                sub = subject,
                aud = audience,
                exp = expirationTime.DateTimeToUnixTime(),
                nbf = notBefore.DateTimeToUnixTime(),
                iat = issuedAt.DateTimeToUnixTime(),
                jti = jwtId,
                userId
            };

            var header = StringToBase64Url(JsonConvert.SerializeObject(headerObj));
            var payload = StringToBase64Url(JsonConvert.SerializeObject(payloadObj));
            var signature = GetSignatureString(header, payload, _accessTokenPrivateKey);

            return new AccessToken(
                header,
                payload,
                signature,
                algorithm,
                tokenType,
                issuer,
                subject,
                audience,
                expirationTime,
                notBefore,
                issuedAt,
                jwtId,
                userId);
        }

        public IRefreshToken CreateRefreshToken(string userId)
        {
            var now = DateTime.UtcNow;

            var algorithm = TokenAlgorithm;
            var tokenType = TokenType;
            var issuer = "My Company";
            var subject = "";
            var audience = "My Platform";
            var expirationTime = now + _authenticationServiceSettings.RefreshTokenLifetime;
            var notBefore = now - TimeSpan.FromMinutes(5);
            var issuedAt = now;
            var jwtId = "";

            var headerObj = new
            {
                alg = algorithm,
                typ = tokenType
            };

            var payloadObj = new
            {
                iss = issuer,
                sub = subject,
                aud = audience,
                exp = expirationTime.DateTimeToUnixTime(),
                nbf = notBefore.DateTimeToUnixTime(),
                iat = issuedAt.DateTimeToUnixTime(),
                jti = jwtId,
                userId
            };

            var header = StringToBase64Url(JsonConvert.SerializeObject(headerObj));
            var payload = StringToBase64Url(JsonConvert.SerializeObject(payloadObj));
            var signature = GetSignatureString(header, payload, _refreshTokenPrivateKey);

            return new RefreshToken(
                header,
                payload,
                signature,
                algorithm,
                tokenType,
                issuer,
                subject,
                audience,
                expirationTime,
                notBefore,
                issuedAt,
                jwtId,
                userId);
        }

        public bool TryParseAccessToken(string token, out IAccessToken accessToken)
        {
            try
            {
                accessToken = ParseAccessToken(token);
                return true;
            }
            catch (Exception)
            {
                accessToken = null;
                return false;
            }
        }

        private IAccessToken ParseAccessToken(string token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            var segments = token.Split('.');
            if (segments.Length != 3)
            {
                throw new ArgumentException("Invalid access token");
            }

            var headerObj = JsonConvert.DeserializeObject<JObject>(
                Base64UrlToString(segments[0]));
            var payloadObj = JsonConvert.DeserializeObject<JObject>(
                Base64UrlToString(segments[1]));

            return new AccessToken(
                segments[0],
                segments[1],
                segments[2],
                headerObj["alg"]?.Value<string>(),
                headerObj["typ"]?.Value<string>(),
                payloadObj["iss"]?.Value<string>(),
                payloadObj["sub"]?.Value<string>(),
                payloadObj["aud"]?.Value<string>(),
                payloadObj["exp"]?.Value<long>().UnixTimeToDateTime(),
                payloadObj["nbf"]?.Value<long>().UnixTimeToDateTime(),
                payloadObj["iat"]?.Value<long>().UnixTimeToDateTime(),
                payloadObj["jti"]?.Value<string>(),
                payloadObj["userId"]?.Value<string>());
        }

        public bool TryParseRefreshToken(string token, out IRefreshToken refreshToken)
        {
            try
            {
                refreshToken = ParseRefreshToken(token);
                return true;
            }
            catch (Exception)
            {
                refreshToken = null;
                return false;
            }
        }

        private IRefreshToken ParseRefreshToken(string token)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            var segments = token.Split('.');
            if (segments.Length != 3)
            {
                throw new ArgumentException("Invalid refresh token");
            }

            var headerObj = JsonConvert.DeserializeObject<JObject>(
                Base64UrlToString(segments[0]));
            var payloadObj = JsonConvert.DeserializeObject<JObject>(
                Base64UrlToString(segments[1]));

            return new RefreshToken(
                segments[0],
                segments[1],
                segments[2],
                headerObj["alg"]?.Value<string>(),
                headerObj["typ"]?.Value<string>(),
                payloadObj["iss"]?.Value<string>(),
                payloadObj["sub"]?.Value<string>(),
                payloadObj["aud"]?.Value<string>(),
                payloadObj["exp"]?.Value<long>().UnixTimeToDateTime(),
                payloadObj["nbf"]?.Value<long>().UnixTimeToDateTime(),
                payloadObj["iat"]?.Value<long>().UnixTimeToDateTime(),
                payloadObj["jti"]?.Value<string>(),
                payloadObj["userId"]?.Value<string>());
        }

        public bool VerifyAccessToken(IAccessToken accessToken)
        {
            return VerifyToken(accessToken, _accessTokenPublicKey);
        }

        public bool VerifyRefreshToken(IRefreshToken refreshToken)
        {
            return VerifyToken(refreshToken, _refreshTokenPublicKey);
        }

        private bool VerifyToken(IToken token, string publicKey)
        {
            if (token == null)
            {
                throw new ArgumentNullException(nameof(token));
            }

            if(token.Algorithm != TokenAlgorithm)
            {
                throw new ArgumentException($"Token must use algorithm {TokenAlgorithm}");
            }

            if (token.TokenType != TokenType)
            {
                throw new ArgumentException($"Token must be of type {TokenType}");
            }

            return token.ExpirationTime > DateTime.UtcNow
                && GetRsaSignatureDeformatter(publicKey)
                .VerifySignature(
                    ComputeEncodedHeaderAndPayloadHash(
                        token.Header,
                        token.Payload),
                    Base64UrlToBytes(
                        token.Signature));
        }

        private RSAPKCS1SignatureDeformatter GetRsaSignatureDeformatter(string publicKey)
        {
            var rsaKeyParameters = (RsaKeyParameters)PublicKeyFactory
                .CreateKey(Convert.FromBase64String(publicKey));

            var rsa = RSA.Create();
            rsa.ImportParameters(
                new RSAParameters
                {
                    Modulus = rsaKeyParameters.Modulus.ToByteArrayUnsigned(),
                    Exponent = rsaKeyParameters.Exponent.ToByteArrayUnsigned()
                });

            var rsaDeformatter = new RSAPKCS1SignatureDeformatter(rsa);
            rsaDeformatter.SetHashAlgorithm("SHA256");
            return rsaDeformatter;
        }

        private byte[] ComputeEncodedHeaderAndPayloadHash(string encodedHeader, string encodedPayload)
        {
            return SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes($"{encodedHeader}.{encodedPayload}"));
        }

        private string GetSignatureString(string header, string payload, string privateKey)
        {
            byte[] bytesToSign = Encoding.UTF8.GetBytes($"{header}.{payload}");

            var rsaPrivateKeyStruct = RsaPrivateKeyStructure.GetInstance(
                (Asn1Sequence)Asn1Object.FromByteArray(
                    Convert.FromBase64String(privateKey)));

            ISigner signer = SignerUtilities.GetSigner("SHA256withRSA");

            signer.Init(true, new RsaKeyParameters(true, rsaPrivateKeyStruct.Modulus, rsaPrivateKeyStruct.PrivateExponent));
            signer.BlockUpdate(bytesToSign, 0, bytesToSign.Length);

            return BytesToBase64Url(signer.GenerateSignature());
        }

        private byte[] Base64UrlToBytes(string encoded)
        {
            return Convert.FromBase64String(
                encoded
                    .Replace('-', '+')
                    .Replace('_', '/')
                    .PadRight(
                        encoded.Length + ((4 - (encoded.Length % 4)) % 4),
                        '='));
        }

        private string BytesToBase64Url(byte[] bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private string StringToBase64Url(string decoded)
        {
            return BytesToBase64Url(Encoding.UTF8.GetBytes(decoded));
        }

        private string Base64UrlToString(string encoded)
        {
            return Encoding.UTF8.GetString(Base64UrlToBytes(encoded));
        }
    }
}
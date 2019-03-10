using Api.Authentication.Services.Interfaces;

namespace Api.Authentication.Services
{
    public class HashService : IHashService
    {
        public bool CompareHash(string value, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(value, hash);
        }

        public string CreateHash(string value)
        {
            return BCrypt.Net.BCrypt.HashPassword(value, 12);
        }
    }
}
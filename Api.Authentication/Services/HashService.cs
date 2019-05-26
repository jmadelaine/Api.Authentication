using Api.Authentication.Services.Interfaces;
using System;

namespace Api.Authentication.Services
{
    public class HashService : IHashService
    {
        public bool CompareHash(string value, string hash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(value, hash);
            }
            catch(Exception)
            {
                return false;
            }

        }

        public string CreateHash(string value)
        {
            return BCrypt.Net.BCrypt.HashPassword(value, 12);
        }
    }
}
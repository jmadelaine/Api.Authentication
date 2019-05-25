using System;
using Api.Authentication.Models.Database;
using Api.Authentication.Services.Interfaces;

namespace Api.Authentication.Services
{
    public class DatabaseAccessServiceMock : IDatabaseAccessService
    {
        private readonly User _user = new User(
            "f6e4abf6-127d-401b-9daf-7cb224b235dc",
            "user1@example.com",
            "user1",
            "$2a$12$N6WazL7x55O0LvCjj6a78.a4mZcBu.yAr4zYQclq32rNb1l2jEfb2", // Oxford01
            "$2a$12$N6WazL7x55O0LvCjj6a78.a4mZcBu.yAr4zYQclq32rNb1l2jEfb2",
            true,
            false,
            true,
            0,
            null);

        public void CreateUser(string id, string email, string username, string passWordHash)
        {
            return;
        }

        public User GetUserByEmail(string email)
        {
            return _user;
        }

        public User GetUserById(string id)
        {
            return _user;
        }

        public User GetUserByUsername(string username)
        {
            return _user;
        }

        public void SetUserFailedConsecutiveSignInAttempts(string id, int failedConsecutiveSignInAttempts)
        {
            return;
        }

        public void SetUserIsEmailVerified(string id, bool isEmailVerified)
        {
            return;
        }

        public void SetUserIsLockedOut(string id, bool isLockedOut)
        {
            return;
        }

        public void SetUserLastSignInUtc(string id, DateTime lastSignInUtc)
        {
            return;
        }

        public void SetUserPasswordResetHash(string id, string passwordResetHash)
        {
            return;
        }
    }
}
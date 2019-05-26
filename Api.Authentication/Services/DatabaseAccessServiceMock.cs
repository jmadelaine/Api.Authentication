using System;
using System.Collections.Generic;
using System.Linq;
using Api.Authentication.Models.Database;
using Api.Authentication.Services.Interfaces;

namespace Api.Authentication.Services
{
    public class DatabaseAccessServiceMock : IDatabaseAccessService
    {
        private List<User> _users = new List<User> {
            new User(
            "f6e4abf6-127d-401b-9daf-7cb224b235dc",
            "user@example.com",
            "user",
            "$2a$12$N6WazL7x55O0LvCjj6a78.a4mZcBu.yAr4zYQclq32rNb1l2jEfb2", // Oxford01
            "$2a$12$N6WazL7x55O0LvCjj6a78.a4mZcBu.yAr4zYQclq32rNb1l2jEfb2",
            true,
            false,
            true,
            0,
            null)
        };

        public void CreateUser(string id, string email, string username, string passWordHash)
        {
            _users.Add(new User(id, email, username, passWordHash, passWordHash, true, false, true, 0, null));
        }

        public User GetUserByEmail(string email)
        {
            return _users.Where(u => u.Email == email).FirstOrDefault();
        }

        public User GetUserById(string id)
        {
            return _users.Where(u => u.Id == id).FirstOrDefault();
        }

        public User GetUserByUsername(string username)
        {
            return _users.Where(u => u.Username == username).FirstOrDefault();
        }

        public void SetUserFailedConsecutiveSignInAttempts(string id, int failedConsecutiveSignInAttempts)
        {
            var user = _users.Where(u => u.Id == id).FirstOrDefault();

            if(user != null)
            {
                var updatedUser =
                    new User(
                        user.Id,
                        user.Email,
                        user.Username,
                        user.PasswordHash,
                        user.PasswordResetHash,
                        user.IsEmailVerified,
                        user.IsLockedOut,
                        user.IsActive,
                        failedConsecutiveSignInAttempts,
                        user.LastSignIn);

                _users.Remove(user);
                _users.Add(updatedUser);
            }
        }

        public void SetUserIsEmailVerified(string id, bool isEmailVerified)
        {
            var user = _users.Where(u => u.Id == id).FirstOrDefault();

            if (user != null)
            {
                var updatedUser =
                    new User(
                        user.Id,
                        user.Email,
                        user.Username,
                        user.PasswordHash,
                        user.PasswordResetHash,
                        isEmailVerified,
                        user.IsLockedOut,
                        user.IsActive,
                        user.FailedConsecutiveSignInAttempts,
                        user.LastSignIn);

                _users.Remove(user);
                _users.Add(updatedUser);
            }
        }

        public void SetUserIsLockedOut(string id, bool isLockedOut)
        {
            var user = _users.Where(u => u.Id == id).FirstOrDefault();

            if (user != null)
            {
                var updatedUser =
                    new User(
                        user.Id,
                        user.Email,
                        user.Username,
                        user.PasswordHash,
                        user.PasswordResetHash,
                        user.IsEmailVerified,
                        isLockedOut,
                        user.IsActive,
                        user.FailedConsecutiveSignInAttempts,
                        user.LastSignIn);

                _users.Remove(user);
                _users.Add(updatedUser);
            }
        }

        public void SetUserLastSignInUtc(string id, DateTime lastSignInUtc)
        {
            var user = _users.Where(u => u.Id == id).FirstOrDefault();

            if (user != null)
            {
                var updatedUser =
                    new User(
                        user.Id,
                        user.Email,
                        user.Username,
                        user.PasswordHash,
                        user.PasswordResetHash,
                        user.IsEmailVerified,
                        user.IsLockedOut,
                        user.IsActive,
                        user.FailedConsecutiveSignInAttempts,
                        lastSignInUtc);

                _users.Remove(user);
                _users.Add(updatedUser);
            }
        }

        public void SetUserPasswordHash(string id, string passwordHash)
        {
            var user = _users.Where(u => u.Id == id).FirstOrDefault();

            if (user != null)
            {
                var updatedUser =
                    new User(
                        user.Id,
                        user.Email,
                        user.Username,
                        passwordHash,
                        user.PasswordResetHash,
                        user.IsEmailVerified,
                        user.IsLockedOut,
                        user.IsActive,
                        user.FailedConsecutiveSignInAttempts,
                        user.LastSignIn);

                _users.Remove(user);
                _users.Add(updatedUser);
            }
        }

        public void SetUserPasswordResetHash(string id, string passwordResetHash)
        {
            var user = _users.Where(u => u.Id == id).FirstOrDefault();

            if (user != null)
            {
                var updatedUser =
                    new User(
                        user.Id,
                        user.Email,
                        user.Username,
                        user.PasswordHash,
                        passwordResetHash,
                        user.IsEmailVerified,
                        user.IsLockedOut,
                        user.IsActive,
                        user.FailedConsecutiveSignInAttempts,
                        user.LastSignIn);

                _users.Remove(user);
                _users.Add(updatedUser);
            }
        }
    }
}
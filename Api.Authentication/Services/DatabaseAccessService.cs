using System;
using Api.Authentication.Database;
using Api.Authentication.Extensions;
using Api.Authentication.Models.Database;
using Api.Authentication.Models.Exceptions;
using Api.Authentication.Services.Interfaces;
using Api.BaseMoveThisToANuget;
using Microsoft.Extensions.Options;
using Neo4j.Driver.V1;

namespace Api.Authentication.Services
{
    public class DatabaseAccessService : IDatabaseAccessService, IDisposable
    {
        private readonly DatabaseSettings _databaseSettings;
        private readonly IDriver _driver;

        public DatabaseAccessService(IOptions<DatabaseSettings> options)
        {
            _databaseSettings = options.Value;
            _driver = GraphDatabase.Driver(
                _databaseSettings.Uri,
                AuthTokens.Basic(
                    _databaseSettings.User,
                    _databaseSettings.Password));
        }

        public void CreateUser(string id, string email, string username, string passwordHash)
        {
            try
            {
                var statement = new Statement(
                    Queries.CreateUser,
                    QueryParams.CreateUser(id, email, username, passwordHash));

                var res = RunStatement(statement);
                // TODO: check result for db exception
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public User GetUserByEmail(string email)
        {
            try
            {
                User user = null;
                var statement = new Statement(
                    Queries.GetUserByEmail,
                    QueryParams.GetUserByEmail(email));

                var res = RunStatement(statement);
                // TODO: check result for db exception

                var record = res.GetOneRecord();
                user = record.CastRecordToObject<User>();

                return user;
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public User GetUserByUsername(string username)
        {
            try
            {
                User user = null;
                var statement = new Statement(
                    Queries.GetUserByUsername,
                    QueryParams.GetUserByUsername(username));

                var res = RunStatement(statement);
                // TODO: check result for db exception

                var record = res.GetOneRecord();
                user = record.CastRecordToObject<User>();

                return user;
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public void SetUserIsLockedOut(string id, bool isLockedOut)
        {
            try
            {
                var statement = new Statement(
                    Queries.SetUserIsLockedOut,
                    QueryParams.SetUserIsLockedOut(id, isLockedOut));

                var res = RunStatement(statement);
                // TODO: check result for db exception
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public void SetUserLastSignInUtc(string id, DateTime lastSignInUtc)
        {
            try
            {
                var statement = new Statement(
                    Queries.SetUserLastSignInUtc,
                    QueryParams.SetUserLastSignInUtc(id, lastSignInUtc));

                var res = RunStatement(statement);
                // TODO: check result for db exception
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public void SetUserFailedConsecutiveSignInAttempts(string id, int failedConsecutiveSignInAttempts)
        {
            try
            {
                var statement = new Statement(
                    Queries.SetUserFailedConsecutiveSignInAttempts,
                    QueryParams.SetUserFailedConsecutiveSignInAttempts(id, failedConsecutiveSignInAttempts));

                var res = RunStatement(statement);
                // TODO: check result for db exception
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public void SetUserIsEmailVerified(string id, bool isEmailVerified)
        {
            try
            {
                var statement = new Statement(
                    Queries.SetUserIsEmailVerified,
                    QueryParams.SetUserIsEmailVerified(id, isEmailVerified));

                var res = RunStatement(statement);
                // TODO: check result for db exception
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        public void SetUserPasswordResetHash(string id, string passwordResetHash)
        {
            try
            {
                var statement = new Statement(
                    Queries.SetUserPasswordResetHash,
                    QueryParams.SetUserPasswordResetHash(id, passwordResetHash));

                var res = RunStatement(statement);
                // TODO: check result for db exception
            }
            catch(Exception e)
            {
                throw new AuthenticationServiceException(e.Message, 5000, "database error");
            }
        }

        private IStatementResult RunStatement(Statement statement)
        {
            IStatementResult res = null;

            using(var session = _driver.Session())
            {
                res = session.Run(statement);
            }

            return res;
        }

        public void Dispose()
        {
            _driver?.Dispose();
        }

        public User GetUserById(string id)
        {
            throw new NotImplementedException();
        }

        public void SetUserPasswordHash(string id, string passwordHash)
        {
            throw new NotImplementedException();
        }
    }
}
using System;
using System.Collections.Generic;

namespace Api.Authentication.Database
{
    public static class QueryParams
    {
        public static IDictionary<string, object> CreateUser (string id, string email, string username, string passwordHash)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "id",
                    id
                },
                {
                    "email",
                    email
                },
                {
                    "username",
                    username
                },
                {
                    "passwordHash",
                    passwordHash
                }
            };
        }

        public static IDictionary<string, object> GetUserByEmail (string email)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "email",
                    email
                }
            };
        }

        public static IDictionary<string, object> GetUserByUsername (string username)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "username",
                    username
                }
            };
        }

        public static IDictionary<string, object> SetUserIsLockedOut (string id, bool isLockedOut)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "id",
                    id
                },
                {
                    "isLockedOut",
                    isLockedOut
                }
            };
        }

        public static IDictionary<string, object> SetUserLastSignIn (string id, DateTime lastSignIn)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "id",
                    id
                },
                {
                    "lastSignIn",
                    lastSignIn
                }
            };
        }

        public static IDictionary<string, object> SetUserFailedConsecutiveSignInAttempts (string id, int failedConsecutiveSignInAttempts)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "id",
                    id
                },
                {
                    "failedConsecutiveSignInAttempts",
                    failedConsecutiveSignInAttempts
                }
            };
        }

        public static IDictionary<string, object> SetUserIsEmailVerified (string id, bool isEmailVerified)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "id",
                    id
                },
                {
                    "isEmailVerified",
                    isEmailVerified
                }
            };
        }

        public static IDictionary<string, object> SetUserPasswordResetHash (string id, string passwordResetHash)
        {
            return new Dictionary<string, object> ()
            {
                {
                    "id",
                    id
                },
                {
                    "passwordResetHash",
                    passwordResetHash
                },
            };
        }
    }
}
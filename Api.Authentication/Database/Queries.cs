namespace Api.Authentication.Database
{
    public static class Queries
    {
        public const string CreateUser = "WITH $id AS id, $username AS username, $email AS email, $passwordHash AS passwordHash CREATE(u:User { id: id, username: username, email: email, passwordHash: passwordHash, isEmailVerified: toBoolean(false), isLockedOut: toBoolean(false), failedConsecutiveSignInAttempts: toInteger(0), isActive: toBoolean(true), lastSignIn: datetime() })";
        public const string GetUserById = "WITH $id AS id MATCH (u:User) WHERE u.id = id RETURN u.isLockedOut AS isLockedOut, u.failedConsecutiveSignInAttempts AS failedConsecutiveSignInAttempts, u.lastSignIn AS lastSignIn, u.id AS id, u.isActive AS isActive, u.email AS email, u.passwordHash AS passwordHash, u.isEmailVerified AS isEmailVerified, u.username AS username";
        public const string GetUserByEmail = "WITH $email AS email MATCH(u:User) WHERE u.email = email RETURN u.isLockedOut AS isLockedOut, u.failedConsecutiveSignInAttempts AS failedConsecutiveSignInAttempts, u.lastSignIn AS lastSignIn, u.id AS id, u.isActive AS isActive, u.email AS email, u.passwordHash AS passwordHash, u.isEmailVerified AS isEmailVerified, u.username AS username";
        public const string GetUserByUsername = "WITH $username AS username MATCH(u:User) WHERE u.username = username RETURN u.isLockedOut AS isLockedOut, u.failedConsecutiveSignInAttempts AS failedConsecutiveSignInAttempts, u.lastSignIn AS lastSignIn, u.id AS id, u.isActive AS isActive, u.email AS email, u.passwordHash AS passwordHash, u.isEmailVerified AS isEmailVerified, u.username AS username";
        public const string SetUserIsLockedOut = "WITH $id AS id, $isLockedOut AS isLockedOut MATCH(u:User) WHERE u.id = id SET u.isLockedOut = toBoolean(isLockedOut)";
        public const string SetUserLastSignInUtc = "WITH $id AS id, $lastSignInUtc AS lastSignInUtc MATCH(u:User) WHERE u.id = id SET u.lastSignInUtc = lastSignInUtc";
        public const string SetUserFailedConsecutiveSignInAttempts = "WITH $id AS id, $failedConsecutiveSignInAttempts AS failedAttempts MATCH(u:User) WHERE u.id = id SET u.failedConsecutiveSignInAttempts = toint(failedAttempts)";
        public const string SetUserIsEmailVerified = "WITH $id AS id, $isEmailVerified AS isEmailVerified MATCH(u:User) WHERE u.id = id SET u.isEmailVerified = toBoolean(isEmailVerified)";
        public const string SetUserPasswordResetHash = "WITH $id AS id, $passwordResetHash AS passwordResetHash MATCH(u:User) WHERE u.id = id SET u.passwordResetHash = passwordResetHash";
    }
}
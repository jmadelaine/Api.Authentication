namespace Api.Authentication.Models.Tokens
{
    public interface IPasswordResetToken : IToken
    {
        string UserEmail { get; }
    }
}
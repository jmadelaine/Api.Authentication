namespace Api.Authentication.Models.Tokens
{
    public interface IRefreshToken : IToken
    {
        string UserId { get; }
    }
}
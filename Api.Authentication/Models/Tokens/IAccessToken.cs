namespace Api.Authentication.Models.Tokens
{
    public interface IAccessToken : IToken
    {
        string UserId { get; }
    }
}
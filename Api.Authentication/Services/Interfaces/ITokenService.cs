namespace Api.Authentication.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(TokenPayload payload);
    }
}
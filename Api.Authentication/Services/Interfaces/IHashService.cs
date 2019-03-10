namespace Api.Authentication.Services.Interfaces
{
    public interface IHashService
    {
        string CreateHash(string value);
        bool CompareHash(string value, string hash);
    }
}
namespace Api.Authentication.Models.Exceptions
{
    public class AuthenticationServiceError
    {
        public string Message
        {
            get;
            set;
        }
        public int Code
        {
            get;
            set;
        }
        public string Source
        {
            get;
            set;
        }
    }
}
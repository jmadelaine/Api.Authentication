namespace Api.Authentication.Models.Email
{
    public class EmailChangeRequest
    {
        public EmailChangeRequest(string oldEmail, string newEmail)
        {
            OldEmail = oldEmail;
            NewEmail = newEmail;
        }

        public string OldEmail { get; }
        public string NewEmail { get; }
    }
}
namespace EventEase.State
{
    public class UserSessionService
    {
        public bool IsLoggedIn { get; private set; }

        public string UserName { get; private set; } = "";

        public string Email { get; private set; } = "";

        public void StartSession(string name, string email)
        {
            IsLoggedIn = true;

            UserName = name;

            Email = email;
        }

        public void ClearSession()
        {
            IsLoggedIn = false;

            UserName = "";

            Email = "";
        }
    }
}
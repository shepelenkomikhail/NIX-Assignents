namespace Stage10
{
    /// <summary>
    /// Contains fields for storing login and password.
    /// </summary>
    public class User
    {
        public string login;
        public string password;

        public User(string login, string password)
        {
            this.login = login;
            this.password = password;
        }
    }
}

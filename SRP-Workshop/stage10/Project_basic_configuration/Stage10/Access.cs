using System.Text;
using Stage10.Constants;

namespace Stage10
{
    /// <summary>
    /// Contains methods for adding a new user, validating the entered data, and user login.
    /// </summary>
    public class Access
    {
        
        private List<User> _users = new List<User>();

        public Access(List<User> users)
        {
           _users = users;
        }

        public bool AddNewUser(User user)
        {
            if (user.login == null || user.password == null)
                return false;

            string fullLogin = user.login.Trim() + AccessConstants.Postfix;

            if (IsLoginInvalid(user.login) || IsLoginWithoutPostfixExists(user.login))
                return false;

            _users.Add(new User(fullLogin, user.password));

            return true;
        }

        public bool RegisterNewUser(string login, string password)
        {
            if (login == null || password == null)
                return false;

            string fullLogin = login.Trim() + AccessConstants.Postfix;

            if (IsLoginInvalid(login) || IsLoginWithoutPostfixExists(login))
                return false;

            _users.Add(new User(login, password));

            return true;
        }

        public bool IsLoginInvalid(string login)
        {
            if (login == null)
                return true;

            return login.Contains("@") || login.Contains(" ");
        }

        public bool IsPasswordContainsSpaces(string password)
        {
            if (password == null)
                return true;

            return password.Contains(" ");
        }

        public bool IsPasswordLongerThanMinLength(string password)
        {
            if (password == null)
                return false;

            return password.Length >= AccessConstants.MinPasswordLength;
        }

        public bool IsLoginWithoutPostfixExists(string login)
        {
            if (login == null)
                return false;

            string fullLogin = login.Trim() + "@gmail.com";
            return _users.Any(user => user.login == fullLogin);
        }

        public bool IsLoginWithPostfixExists(string login)
        {
            if (login == null)
                return false;

            return _users.Any(user => user.login == login.Trim());
        }

        public int GetLoginIndex(string login)
        {
            if (login == null)
                return -1;

            return _users.FindIndex(user => user.login == login.Trim());
        }

        public bool IsLoginMatchesWithPassword(User user)
        {
            if (user.login == null || user.password == null)
                return false;

            return _users.Any(user => user.login == user.login && user.password == user.password);
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            foreach (var user in _users)
            {
                sb.AppendLine($"{user.login}:{user.password}");
            }

            return sb.ToString();
        }
    }

}
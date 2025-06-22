using System.Text;
using Stage8.Constants;

namespace Stage8
{
    public class Access
    {
        private struct Credentials
        {
            public string login;
            public string password;
        }

        private List<Credentials> _users = new List<Credentials>();

        public Access(string[] logins, string[] passwords)
        {
            if (logins == null || passwords == null)
                throw new ArgumentNullException("Login and password arrays cannot be null.");

            if (logins.Length != passwords.Length)
                throw new ArgumentException("Login and password counts must match.");

            for (int i = 0; i < logins.Length; i++)
            {
                Credentials credentials = new Credentials();
                credentials.login = logins[i];
                credentials.password = passwords[i];
                _users.Add(credentials);
            }
        }

        public bool AddNewLoginAndPassword(string login, string password)
        {
            if (login == null || password == null)
                return false;

            string fullLogin = login.Trim() + AccessConstants.Postfix;

            if (IsLoginInvalid(login) || IsLoginWithoutPostfixExists(login))
                return false;

            _users.Add(new Credentials
            {
                login = fullLogin,
                password = password
            });

            return true;
        }

        public bool RegisterNewUser(string login, string password)
        {
            if (login == null || password == null)
                return false;

            string fullLogin = login.Trim() + AccessConstants.Postfix;

            if (IsLoginInvalid(login) || IsLoginWithoutPostfixExists(login))
                return false;

            _users.Add(new Credentials
            {
                login = fullLogin,
                password = password
            });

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

        public bool IsLoginMatchesWithPassword(string login, string password)
        {
            if (login == null || password == null)
                return false;

            return _users.Any(user => user.login == login && user.password == password);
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
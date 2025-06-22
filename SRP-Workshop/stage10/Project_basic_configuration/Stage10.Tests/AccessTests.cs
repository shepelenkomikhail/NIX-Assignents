namespace Stage10
{
    public class AccessTests
    {
        [Fact]
        public void RegisterNewUser_NullLogin_ReturnFalse()
        {
            // Arrange
            var user = new User(null, "12345");
            var access = new Access(null);

            // Act
            var actual = access.RegisterNewUser(user);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void RegisterNewUser_UserWithNullPassword_ReturnFalse()
        {
            // Arrange
            var user = new User("login@gmail.com", null);
            var access = new Access(null);

            // Act
            var actual = access.RegisterNewUser(user);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void RegisterNewUser_UserWithValidLoginAndPassword_ReturnTrue()
        {
            // Arrange
            string login = "peter@gmail.com";
            string password = "1_2345";
            var user = new User(login, password);
            List<User> users = new List<User>();
            var access = new Access(users);

            // Act
            var actual = access.RegisterNewUser(user);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginInvalid_LoginWithForbiddenCharacter_ReturnTrue()
        {
            // Arrange
            string login = "hello@gmail.com";
            string password = "1_2345";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginInvalid(login);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginInvalid_LoginWithSpaces_ReturnTrue()
        {
            // Arrange (invalid login)
            string login = "hello world";
            string password = "1_2345";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginInvalid(login);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginInvalid_ValidLogin_ReturnFalse()
        {
            // Arrange (short login)
            string login = "hello";
            string password = "1_2345";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginInvalid(login);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsPasswordContainsSpaces_PasswordWithSpaces_ReturnTrue()
        {
            // Arrange
            string login = "hello";
            string password = "hel lo";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsPasswordContainsSpaces(password);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsPasswordContainsSpaces_PasswordWithoutSpaces_ReturnFalse()
        {
            // Arrange
            string login = "hello";
            var password = "helloworld";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsPasswordContainsSpaces(password);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsPasswordLongerThanMinLength_PasswordLessThanMinLength_ReturnFalse()
        {
            // Arrange
            string login = "hello";
            string password = "hel";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsPasswordLongerThanMinLength(password);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsPasswordLongerThanMinLength_PasswordLargerThanMinLength_ReturnTrue()
        {
            // Arrange
            string login = "hello";
            string password = "helloworld";
            List<User> users = new List<User>() { new User(login, password) };
            var access = new Access(users);

            // Act
            var actual = access.IsPasswordLongerThanMinLength(password);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginWithoutPostfixExists_NonExistentLogin_ReturnFalse()
        {
            // Arrange
            string newLogin = "peter";
            string initialLogin = "login@gmail.com";
            string initialPassword = "12345";
            List<User> users = new List<User>() { new User(initialLogin, initialPassword) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginWithoutPostfixExists(newLogin);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsLoginWithoutPostfixExists_ExistentLogin_ReturnTrue()
        {
            // Arrange
            var newLogin = "login";
            string initialLogin = "login@gmail.com";
            string initialPassword = "12345";
            List<User> users = new List<User>() { new User(initialLogin, initialPassword) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginWithoutPostfixExists(newLogin);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginWithPostfixExists_ExistentLogin_ReturnTrue()
        {
            // Arrange
            string newLogin = "login@gmail.com";
            string initialLogin = "login@gmail.com";
            string initialPassword = "12345";
            var users = new List<User>() { new User(initialLogin, initialPassword) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginWithPostfixExists(newLogin);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginWithPostfixExists_NonExistentLogin_ReturnFalse()
        {
            // Arrange
            string newLogin = "peter@gmail.com";
            string initialLogin = "login@gmail.com";
            string initialPassword = "12345";
            var users = new List<User>() { new User(initialLogin, initialPassword) };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginWithPostfixExists(newLogin);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsLoginMatchesWithPassword_ExistedPassword_ReturnTrue()
        {
            // Arrange
            var initialUser = new User("login@gmail.com", "12345");
            var users = new List<User>() { initialUser };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginMatchesWithPassword(initialUser);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsExistPasswordEnter_NonExistedPassword_ReturnFalse()
        {
            // Arrange
            var correctUser = new User("login@gmail.com", "123457");
            var userWithWrongPassword = new User("login@gmail.com", "12345");
            var users = new List<User>() { correctUser };
            var access = new Access(users);

            // Act
            var actual = access.IsLoginMatchesWithPassword(userWithWrongPassword);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void ToString_AccessObjectWithToAccounts_ExpectedString()
        {
            // Arrange
            var users = new List<User>() { new User("login@gmail.com", "12345"), 
                new User("peter@gmail.com", "6543210")};
            var access = new Access(users);

            var expected = "1 - user login > login@gmail.com\r\n" +
                           "1 - user password > 12345\r\n" +
                           "2 - user login > peter@gmail.com\r\n" +
                           "2 - user password > 6543210\r\n";

            // Act
            var actual = access.ToString();

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}
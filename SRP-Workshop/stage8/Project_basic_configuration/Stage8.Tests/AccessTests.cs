namespace Stage8.Tests
{
    public class AccessTests
    {
        [Fact]
        public void RegisterNewUser_NullLogin_ReturnFalse()
        {
            // Arrange
            string login = null;
            string password = "12345";
            var access = new Access(null, null);

            // Act
            var actual = access.RegisterNewUser(login, password);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void RegisterNewUser_UserWithNullPassword_ReturnFalse()
        {
            // Arrange
            string login = "login@gmail.com";
            string password = null;
            var access = new Access(null, null);

            // Act
            var actual = access.RegisterNewUser(login, password);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void RegisterNewUser_UserWithValidLoginAndPassword_ReturnTrue()
        {
            // Arrange
            string login = "peter@gmail.com";
            string password = "1_2345";
            var access = new Access(null, null);

            // Act
            var actual = access.RegisterNewUser(login, password);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginInvalid_LoginWithForbiddenCharacter_ReturnTrue()
        {
            // Arrange
            string login = "hello@gmail.com";
            string password = "1_2345";
            var access = new Access(null, null);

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
            var access = new Access(null, null);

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
            var access = new Access(null, null);

            // Act
            var actual = access.IsLoginInvalid(login);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsPasswordContainsSpaces_PasswordWithSpaces_ReturnTrue()
        {
            // Arrange
            string password = "hel lo";
            var access = new Access(null, null);

            // Act
            var actual = access.IsPasswordContainsSpaces(password);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsPasswordContainsSpaces_PasswordWithoutSpaces_ReturnFalse()
        {
            // Arrange
            var password = "helloworld";
            var access = new Access(null, null);

            // Act
            var actual = access.IsPasswordContainsSpaces(password);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsPasswordLongerThanMinLength_PasswordLessThanMinLength_ReturnFalse()
        {
            // Arrange
            string password = "hel";
            var access = new Access(null, null);

            // Act
            var actual = access.IsPasswordLongerThanMinLength(password);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsPasswordLongerThanMinLength_PasswordLargerThanMinLength_ReturnTrue()
        {
            // Arrange
            string password = "helloworld";
            var access = new Access(null, null);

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
            var access = new Access(["login@gmail.com"], ["12345"]);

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
            var access = new Access(["login@gmail.com"], ["12345"]);

            // Act
            var actual = access.IsLoginWithoutPostfixExists(newLogin);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsLoginWithPostfixExists_ExistentLogin_ReturnTrue()
        {
            // Arrange
            var newLogin = "login@gmail.com";
            var access = new Access(["login@gmail.com"], ["12345"]);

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
            var access = new Access(["login@gmail.com"], ["12345"]);

            // Act
            var actual = access.IsLoginWithPostfixExists(newLogin);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void IsLoginMatchesWithPassword_ExistedPassword_ReturnTrue()
        {
            // Arrange
            string initialLogin = "login@gmail.com";
            string enteredPassword = "12345";
            var access = new Access(["login@gmail.com"], ["12345"]);

            // Act
            var actual = access.IsLoginMatchesWithPassword(initialLogin, enteredPassword);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public void IsExistPasswordEnter_NonExistedPassword_ReturnFalse()
        {
            // Arrange
            string initialLogin = "login@gmail.com";
            string enteredPassword = "123457";
            var access = new Access(["login@gmail.com"], ["12345"]);

            // Act
            var actual = access.IsLoginMatchesWithPassword(initialLogin, enteredPassword);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public void ToString_AccessObjectWithToAccounts_ExpectedString()
        {
            // Arrange
            var access = new Access(["login@gmail.com", "peter@gmail.com"], ["12345", "6543210"]);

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
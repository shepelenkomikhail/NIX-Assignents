namespace Stage10.Tests
{
    public class UserTests
    {
        [Fact]
        public void User_UserObject_ExpectedString()
        {
            // Arrange
            var data = new User("login@gmail.com", "password");
            var expected = "login@gmail.com" + "password";

            // Act
            var actual = data.Login + data.Password;

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void User_UserObjectWithOneAccount_ExpectedString()
        {
            // Arrange
            var data = new User("login@gmail.com", "password");
            data.Login = "newlogin@gmail.com";
            data.Password = "newpassword";
            var expected = "newlogin@gmail.com" + "newpassword";

            // Act
            var actual = data.Login + data.Password;

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}

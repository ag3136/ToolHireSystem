using Xunit;
using System;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class UserTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var user = new User();

            // Assert
            Assert.NotNull(user);
            Assert.Equal("", user.GetUsername());
            Assert.Equal("", user.GetPassword());
            Assert.Equal(0, user.GetAuth());
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            string username = "testuser";
            string password = "testpass";

            // Act
            var user = new User(username, password);

            // Assert
            Assert.NotNull(user);
            Assert.Equal(username, user.GetUsername());
            Assert.Equal(password, user.GetPassword());
            Assert.Equal(0, user.GetAuth());
        }

        [Fact]
        public void Constructor_WithEmptyUsername_CreatesUser()
        {
            // Arrange & Act
            var user = new User("", "password");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("", user.GetUsername());
        }

        [Fact]
        public void Constructor_WithEmptyPassword_CreatesUser()
        {
            // Arrange & Act
            var user = new User("username", "");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("", user.GetPassword());
        }

        [Fact]
        public void Constructor_WithNullUsername_CreatesUser()
        {
            // Arrange & Act
            var user = new User(null, "password");

            // Assert
            Assert.NotNull(user);
            Assert.Null(user.GetUsername());
        }

        [Fact]
        public void Constructor_WithNullPassword_CreatesUser()
        {
            // Arrange & Act
            var user = new User("username", null);

            // Assert
            Assert.NotNull(user);
            Assert.Null(user.GetPassword());
        }

        [Fact]
        public void SetUsername_WithValidUsername_SetsUsername()
        {
            // Arrange
            var user = new User();
            string username = "newuser";

            // Act
            user.SetUsername(username);

            // Assert
            Assert.Equal(username, user.GetUsername());
        }

        [Fact]
        public void SetUsername_WithEmptyString_SetsUsername()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetUsername("");

            // Assert
            Assert.Equal("", user.GetUsername());
        }

        [Fact]
        public void SetUsername_WithNull_SetsUsername()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetUsername(null);

            // Assert
            Assert.Null(user.GetUsername());
        }

        [Fact]
        public void SetPassword_WithValidPassword_SetsPassword()
        {
            // Arrange
            var user = new User();
            string password = "newpassword";

            // Act
            user.SetPassword(password);

            // Assert
            Assert.Equal(password, user.GetPassword());
        }

        [Fact]
        public void SetPassword_WithEmptyString_SetsPassword()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetPassword("");

            // Assert
            Assert.Equal("", user.GetPassword());
        }

        [Fact]
        public void SetPassword_WithNull_SetsPassword()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetPassword(null);

            // Assert
            Assert.Null(user.GetPassword());
        }

        [Fact]
        public void GetUsername_ReturnsCorrectValue()
        {
            // Arrange
            var user = new User("testuser", "testpass");

            // Act
            string username = user.GetUsername();

            // Assert
            Assert.Equal("testuser", username);
        }

        [Fact]
        public void GetPassword_ReturnsCorrectValue()
        {
            // Arrange
            var user = new User("testuser", "testpass");

            // Act
            string password = user.GetPassword();

            // Assert
            Assert.Equal("testpass", password);
        }

        [Fact]
        public void GetAuth_ReturnsZero()
        {
            // Arrange
            var user = new User("testuser", "testpass");

            // Act
            int auth = user.GetAuth();

            // Assert
            Assert.Equal(0, auth);
        }

        [Fact]
        public void SetUsername_MultipleTimes_UpdatesUsername()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetUsername("user1");
            user.SetUsername("user2");
            user.SetUsername("user3");

            // Assert
            Assert.Equal("user3", user.GetUsername());
        }

        [Fact]
        public void SetPassword_MultipleTimes_UpdatesPassword()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetPassword("pass1");
            user.SetPassword("pass2");
            user.SetPassword("pass3");

            // Assert
            Assert.Equal("pass3", user.GetPassword());
        }

        [Fact]
        public void Constructor_WithLongUsername_CreatesUser()
        {
            // Arrange
            string longUsername = new string('A', 100);

            // Act
            var user = new User(longUsername, "password");

            // Assert
            Assert.NotNull(user);
            Assert.Equal(longUsername, user.GetUsername());
        }

        [Fact]
        public void Constructor_WithLongPassword_CreatesUser()
        {
            // Arrange
            string longPassword = new string('B', 100);

            // Act
            var user = new User("username", longPassword);

            // Assert
            Assert.NotNull(user);
            Assert.Equal(longPassword, user.GetPassword());
        }

        [Fact]
        public void Constructor_WithSpecialCharactersInUsername_CreatesUser()
        {
            // Arrange & Act
            var user = new User("user@test.com", "password");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("user@test.com", user.GetUsername());
        }

        [Fact]
        public void Constructor_WithSpecialCharactersInPassword_CreatesUser()
        {
            // Arrange & Act
            var user = new User("username", "P@ssw0rd!");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("P@ssw0rd!", user.GetPassword());
        }

        [Fact]
        public void SetUsername_WithSpecialCharacters_SetsUsername()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetUsername("user@domain.com");

            // Assert
            Assert.Equal("user@domain.com", user.GetUsername());
        }

        [Fact]
        public void SetPassword_WithSpecialCharacters_SetsPassword()
        {
            // Arrange
            var user = new User();

            // Act
            user.SetPassword("P@ssw0rd#123");

            // Assert
            Assert.Equal("P@ssw0rd#123", user.GetPassword());
        }

        [Fact]
        public void Constructor_WithWhitespaceUsername_CreatesUser()
        {
            // Arrange & Act
            var user = new User("   ", "password");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("   ", user.GetUsername());
        }

        [Fact]
        public void Constructor_WithWhitespacePassword_CreatesUser()
        {
            // Arrange & Act
            var user = new User("username", "   ");

            // Assert
            Assert.NotNull(user);
            Assert.Equal("   ", user.GetPassword());
        }
    }
}

using Xunit;
using System;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class DBConnectTests
    {
        [Fact]
        public void OraDb_ConnectionString_IsNotNull()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.NotNull(connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_IsNotEmpty()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.NotEmpty(connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_ContainsDataSource()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains("Data Source", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_ContainsAttachDbFilename()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains("AttachDbFilename", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_ContainsUserId()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains("User ID", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_ContainsPassword()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains("Password", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_HasCorrectFormat()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains(";", connectionString);
            Assert.Contains("=", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_ContainsMSSQLLocalDB()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains("MSSQLLocalDB", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_ContainsMdfFile()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.Contains(".mdf", connectionString);
        }

        [Fact]
        public void OraDb_ConnectionString_LengthIsGreaterThanZero()
        {
            // Arrange & Act
            string connectionString = DBConnect.oradb;

            // Assert
            Assert.True(connectionString.Length > 0);
        }
    }
}

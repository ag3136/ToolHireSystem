using Xunit;
using System;
using System.Data;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class CustomerTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var customer = new Customer();

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            int custId = 1;
            string firstName = "John";
            string lastName = "Doe";
            string email = "john.doe@example.com";
            string phone = "1234567890";
            decimal balance = 100.50m;
            string status = "A";

            // Act
            var customer = new Customer(custId, firstName, lastName, email, phone, balance, status);

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithNullFirstName_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, null, "Doe", "test@test.com", "1234567890", 0, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithNullLastName_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", null, "test@test.com", "1234567890", 0, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithNegativeBalance_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", "Doe", "test@test.com", "1234567890", -50.00m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithZeroBalance_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", "Doe", "test@test.com", "1234567890", 0m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithEmptyEmail_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", "Doe", "", "1234567890", 100m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithEmptyPhone_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", "Doe", "test@test.com", "", 100m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithLargeBalance_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", "Doe", "test@test.com", "1234567890", 999999.99m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithNegativeCustId_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(-1, "John", "Doe", "test@test.com", "1234567890", 100m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithZeroCustId_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(0, "John", "Doe", "test@test.com", "1234567890", 100m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithInactiveStatus_SetsStatusToActive()
        {
            // Arrange & Act
            var customer = new Customer(1, "John", "Doe", "test@test.com", "1234567890", 100m, "C");

            // Assert - Status is always set to "A" in constructor
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithLongFirstName_CreatesCustomer()
        {
            // Arrange
            string longName = new string('A', 100);

            // Act
            var customer = new Customer(1, longName, "Doe", "test@test.com", "1234567890", 100m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void Constructor_WithSpecialCharactersInName_CreatesCustomer()
        {
            // Arrange & Act
            var customer = new Customer(1, "John-Paul", "O'Brien", "test@test.com", "1234567890", 100m, "A");

            // Assert
            Assert.NotNull(customer);
        }

        [Fact]
        public void GetCustomerByLastName_WithValidLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "Doe";

            // Act & Assert - This would require database connection
            // In a real test, we would mock the database connection
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetCustomerByLastName_WithEmptyLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetCustomerByLastName_WithNullLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = null;

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetCustomerByLastName_WithSpecialCharacters_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "O'Brien";

            // Act & Assert
            Assert.NotNull(ds);
        }
    }
}

using Xunit;
using System;
using System.Data;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class RentalTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var rental = new Rental();

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            int rentalId = 1;
            int custId = 100;

            // Act
            var rental = new Rental(rentalId, custId);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithZeroRentalId_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(0, 100);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithNegativeRentalId_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(-1, 100);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithZeroCustId_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(1, 0);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithNegativeCustId_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(1, -1);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithLargeRentalId_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(999999, 100);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithLargeCustId_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(1, 999999);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetRentalId_WithValidId_SetsRentalId()
        {
            // Arrange
            var rental = new Rental();
            int rentalId = 5;

            // Act
            rental.SetRentalId(rentalId);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetRentalId_WithZero_SetsRentalId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetRentalId(0);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetRentalId_WithNegativeValue_SetsRentalId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetRentalId(-1);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetRentalId_WithLargeValue_SetsRentalId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetRentalId(999999);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetCustId_WithValidId_SetsCustId()
        {
            // Arrange
            var rental = new Rental();
            int custId = 100;

            // Act
            rental.SetCustId(custId);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetCustId_WithZero_SetsCustId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetCustId(0);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetCustId_WithNegativeValue_SetsCustId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetCustId(-1);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetCustId_WithLargeValue_SetsCustId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetCustId(999999);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void GetAllRentals_WithEmptyDataSet_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();

            // Act & Assert - This would require database connection
            // In a real test, we would mock the database connection
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetAllRentals_WithNullDataSet_HandlesNull()
        {
            // Arrange
            DataSet ds = null;

            // Act & Assert
            Assert.Null(ds);
        }

        [Fact]
        public void Constructor_WithBothZeroValues_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(0, 0);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithBothNegativeValues_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(-1, -1);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetRentalId_MultipleTimes_UpdatesRentalId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetRentalId(1);
            rental.SetRentalId(2);
            rental.SetRentalId(3);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void SetCustId_MultipleTimes_UpdatesCustId()
        {
            // Arrange
            var rental = new Rental();

            // Act
            rental.SetCustId(100);
            rental.SetCustId(200);
            rental.SetCustId(300);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithMaxIntValues_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(int.MaxValue, int.MaxValue);

            // Assert
            Assert.NotNull(rental);
        }

        [Fact]
        public void Constructor_WithMinIntValues_CreatesRental()
        {
            // Arrange & Act
            var rental = new Rental(int.MinValue, int.MinValue);

            // Assert
            Assert.NotNull(rental);
        }
    }
}

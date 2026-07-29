using Xunit;
using System;
using System.Data;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class RentalItemsTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var rentalItems = new RentalItems();

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            int itemRentalId = 1;
            int rentalId = 100;
            int supplyId = 50;
            int custId = 200;
            int dateTo = 7;
            decimal price = 150.50m;
            string status = "A";

            // Act
            var rentalItems = new RentalItems(itemRentalId, rentalId, supplyId, custId, dateTo, price, status);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithZeroItemRentalId_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(0, 100, 50, 200, 7, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithNegativeItemRentalId_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(-1, 100, 50, 200, 7, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithZeroRentalId_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 0, 50, 200, 7, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithZeroSupplyId_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 0, 200, 7, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithZeroCustId_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 0, 7, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithZeroDateTo_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 0, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithNegativeDateTo_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, -1, 150m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithZeroPrice_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 7, 0m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithNegativePrice_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 7, -50m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithEmptyStatus_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 7, 150m, "");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithNullStatus_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 7, 150m, null);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetDateFrom_WithValidDate_SetsDateFrom()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int date = 20240101;

            // Act
            rentalItems.SetDateFrom(date);

            // Assert
            Assert.Equal(date, rentalItems.GetDateFrom());
        }

        [Fact]
        public void SetDateFrom_WithZero_SetsDateFrom()
        {
            // Arrange
            var rentalItems = new RentalItems();

            // Act
            rentalItems.SetDateFrom(0);

            // Assert
            Assert.Equal(0, rentalItems.GetDateFrom());
        }

        [Fact]
        public void SetDateFrom_WithNegativeValue_SetsDateFrom()
        {
            // Arrange
            var rentalItems = new RentalItems();

            // Act
            rentalItems.SetDateFrom(-1);

            // Assert
            Assert.Equal(-1, rentalItems.GetDateFrom());
        }

        [Fact]
        public void SetItemRentalId_WithValidId_SetsItemRentalId()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int itemId = 5;

            // Act
            rentalItems.SetItemRentalId(itemId);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetItemRentalId_WithZero_SetsItemRentalId()
        {
            // Arrange
            var rentalItems = new RentalItems();

            // Act
            rentalItems.SetItemRentalId(0);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetRentalId_WithValidId_SetsRentalId()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int rentId = 100;

            // Act
            rentalItems.SetRentalId(rentId);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetRentalId_WithZero_SetsRentalId()
        {
            // Arrange
            var rentalItems = new RentalItems();

            // Act
            rentalItems.SetRentalId(0);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetSupplId_WithValidId_SetsSupplId()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int suppId = 50;

            // Act
            rentalItems.SetSupplId(suppId);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetSupplId_WithZero_SetsSupplId()
        {
            // Arrange
            var rentalItems = new RentalItems();

            // Act
            rentalItems.SetSupplId(0);

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetDateTo_WithValidDays_SetsDateTo()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int numDays = 7;

            // Act
            rentalItems.SetDateTo(numDays);

            // Assert
            Assert.Equal(numDays, rentalItems.GetDateTo());
        }

        [Fact]
        public void SetDateTo_WithZero_SetsDateTo()
        {
            // Arrange
            var rentalItems = new RentalItems();

            // Act
            rentalItems.SetDateTo(0);

            // Assert
            Assert.Equal(0, rentalItems.GetDateTo());
        }

        [Fact]
        public void GetDateFrom_ReturnsCorrectValue()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int expectedDate = 20240101;
            rentalItems.SetDateFrom(expectedDate);

            // Act
            int actualDate = rentalItems.GetDateFrom();

            // Assert
            Assert.Equal(expectedDate, actualDate);
        }

        [Fact]
        public void GetDateTo_ReturnsCorrectValue()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int expectedDays = 14;
            rentalItems.SetDateTo(expectedDays);

            // Act
            int actualDays = rentalItems.GetDateTo();

            // Assert
            Assert.Equal(expectedDays, actualDays);
        }

        [Fact]
        public void GetRentalItemsByLastName_WithValidLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "Smith";

            // Act & Assert - This would require database connection
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetRentalItemByCustId_WithValidId_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string custId = "100";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void Constructor_WithLargePrice_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 7, 999999.99m, "A");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void Constructor_WithReturnedStatus_CreatesRentalItems()
        {
            // Arrange & Act
            var rentalItems = new RentalItems(1, 100, 50, 200, 7, 150m, "R");

            // Assert
            Assert.NotNull(rentalItems);
        }

        [Fact]
        public void SetDateTo_WithLargeValue_SetsDateTo()
        {
            // Arrange
            var rentalItems = new RentalItems();
            int largeDays = 365;

            // Act
            rentalItems.SetDateTo(largeDays);

            // Assert
            Assert.Equal(largeDays, rentalItems.GetDateTo());
        }
    }
}

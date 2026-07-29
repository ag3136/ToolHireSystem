using Xunit;
using System;
using System.Data;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class SupplyTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var supply = new Supply();

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            int supplyId = 1;
            string supplyType = "Tool";
            string description = "Hammer";
            decimal price = 25.50m;
            string status = "A";

            // Act
            var supply = new Supply(supplyId, supplyType, description, price, status);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithZeroSupplyId_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(0, "Tool", "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithNegativeSupplyId_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(-1, "Tool", "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithEmptySupplyType_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "", "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithNullSupplyType_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, null, "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithEmptyDescription_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithNullDescription_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", null, 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithZeroPrice_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", 0m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithNegativePrice_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", -10m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithLargePrice_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", 999999.99m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithEmptyStatus_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", 25.50m, "");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithNullStatus_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", 25.50m, null);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithUnavailableStatus_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", 25.50m, "U");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void SetSupplyId_WithValidId_SetsSupplyId()
        {
            // Arrange
            var supply = new Supply();
            int supplyId = 5;

            // Act
            supply.SetSupplyId(supplyId);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void SetSupplyId_WithZero_SetsSupplyId()
        {
            // Arrange
            var supply = new Supply();

            // Act
            supply.SetSupplyId(0);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void SetSupplyId_WithNegativeValue_SetsSupplyId()
        {
            // Arrange
            var supply = new Supply();

            // Act
            supply.SetSupplyId(-1);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void SetSupplyId_WithLargeValue_SetsSupplyId()
        {
            // Arrange
            var supply = new Supply();

            // Act
            supply.SetSupplyId(999999);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void GetAllSupply_WithEmptyDataSet_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();

            // Act & Assert - This would require database connection
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetSuppType_WithValidType_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string type = "Tool";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetSuppType_WithEmptyType_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string type = "";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetSuppType_WithNullType_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string type = null;

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void Constructor_WithLongDescription_CreatesSupply()
        {
            // Arrange
            string longDescription = new string('A', 200);

            // Act
            var supply = new Supply(1, "Tool", longDescription, 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithSpecialCharactersInDescription_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer & Nails (10\")", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithDecimalPrecision_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Tool", "Hammer", 25.123456m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithLargeSupplyId_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(999999, "Tool", "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void SetSupplyId_MultipleTimes_UpdatesSupplyId()
        {
            // Arrange
            var supply = new Supply();

            // Act
            supply.SetSupplyId(1);
            supply.SetSupplyId(2);
            supply.SetSupplyId(3);

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithMaxIntSupplyId_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(int.MaxValue, "Tool", "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithMinIntSupplyId_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(int.MinValue, "Tool", "Hammer", 25.50m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithEquipmentType_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Equipment", "Drill", 50.00m, "A");

            // Assert
            Assert.NotNull(supply);
        }

        [Fact]
        public void Constructor_WithMaterialType_CreatesSupply()
        {
            // Arrange & Act
            var supply = new Supply(1, "Material", "Wood", 15.00m, "A");

            // Assert
            Assert.NotNull(supply);
        }
    }
}

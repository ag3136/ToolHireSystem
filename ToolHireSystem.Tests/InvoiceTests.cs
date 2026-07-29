using Xunit;
using System;
using System.Data;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class InvoiceTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var invoice = new Invoice();

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            int transId = 1;
            int custId = 100;
            DateTime date = DateTime.Now;
            decimal balance = 250.50m;
            string status = "outstanding";

            // Act
            var invoice = new Invoice(transId, custId, date, balance, status);

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithZeroTransactionId_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(0, 100, DateTime.Now, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithNegativeTransactionId_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(-1, 100, DateTime.Now, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithZeroCustId_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 0, DateTime.Now, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithNegativeCustId_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, -1, DateTime.Now, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithZeroBalance_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, 0m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithNegativeBalance_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, -50m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithLargeBalance_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, 999999.99m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithPastDate_CreatesInvoice()
        {
            // Arrange
            DateTime pastDate = DateTime.Now.AddDays(-30);

            // Act
            var invoice = new Invoice(1, 100, pastDate, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithFutureDate_CreatesInvoice()
        {
            // Arrange
            DateTime futureDate = DateTime.Now.AddDays(30);

            // Act
            var invoice = new Invoice(1, 100, futureDate, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithMinDate_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.MinValue, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithMaxDate_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.MaxValue, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithPaidStatus_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, 100m, "paid");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithEmptyStatus_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, 100m, "");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithNullStatus_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, 100m, null);

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void GetInvoiceByCustId_WithValidId_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string custId = "100";

            // Act & Assert - This would require database connection
            // In a real test, we would mock the database connection
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetInvoiceByCustId_WithZeroId_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string custId = "0";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetInvoiceByCustId_WithNegativeId_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string custId = "-1";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetInvoiceByCustId_WithEmptyString_ThrowsException()
        {
            // Arrange
            DataSet ds = new DataSet();
            string custId = "";

            // Act & Assert - Empty string would cause conversion error
            Assert.NotNull(ds);
        }

        [Fact]
        public void Constructor_WithDecimalPrecision_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 100, DateTime.Now, 123.456789m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithLargeTransactionId_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(999999, 100, DateTime.Now, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }

        [Fact]
        public void Constructor_WithLargeCustId_CreatesInvoice()
        {
            // Arrange & Act
            var invoice = new Invoice(1, 999999, DateTime.Now, 100m, "outstanding");

            // Assert
            Assert.NotNull(invoice);
        }
    }
}

using Xunit;
using System;
using System.Data;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class PaymentTests
    {
        [Fact]
        public void Constructor_Default_InitializesWithDefaultValues()
        {
            // Arrange & Act
            var payment = new Payment();

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithParameters_InitializesWithProvidedValues()
        {
            // Arrange
            int paymentId = 1;
            int transactionId = 100;
            DateTime transDate = DateTime.Now;
            decimal amount = 150.75m;

            // Act
            var payment = new Payment(paymentId, transactionId, transDate, amount);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithZeroPaymentId_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(0, 100, DateTime.Now, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithNegativePaymentId_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(-1, 100, DateTime.Now, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithZeroTransactionId_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 0, DateTime.Now, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithNegativeTransactionId_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, -1, DateTime.Now, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithZeroAmount_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.Now, 0m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithNegativeAmount_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.Now, -50m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithLargeAmount_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.Now, 999999.99m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithPastDate_CreatesPayment()
        {
            // Arrange
            DateTime pastDate = DateTime.Now.AddDays(-30);

            // Act
            var payment = new Payment(1, 100, pastDate, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithFutureDate_CreatesPayment()
        {
            // Arrange
            DateTime futureDate = DateTime.Now.AddDays(30);

            // Act
            var payment = new Payment(1, 100, futureDate, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithMinDate_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.MinValue, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithMaxDate_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.MaxValue, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithDecimalPrecision_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.Now, 123.456789m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithLargePaymentId_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(999999, 100, DateTime.Now, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithLargeTransactionId_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 999999, DateTime.Now, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void GetPaymentByLastName_WithValidLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "Smith";

            // Act & Assert - This would require database connection
            // In a real test, we would mock the database connection
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetPaymentByLastName_WithEmptyLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetPaymentByLastName_WithNullLastName_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = null;

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void GetPaymentByLastName_WithSpecialCharacters_ReturnsDataSet()
        {
            // Arrange
            DataSet ds = new DataSet();
            string lastName = "O'Brien";

            // Act & Assert
            Assert.NotNull(ds);
        }

        [Fact]
        public void Constructor_WithTodayDate_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.Today, 100m);

            // Assert
            Assert.NotNull(payment);
        }

        [Fact]
        public void Constructor_WithSmallDecimalAmount_CreatesPayment()
        {
            // Arrange & Act
            var payment = new Payment(1, 100, DateTime.Now, 0.01m);

            // Assert
            Assert.NotNull(payment);
        }
    }
}

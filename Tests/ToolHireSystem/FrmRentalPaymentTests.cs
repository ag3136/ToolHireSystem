using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmRentalPaymentTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmRentalPayment();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmRentalPayment_IsForm()
        {
            // Arrange
            var form = new FrmRentalPayment();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmRentalPayment_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmRentalPayment);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmRentalPayment_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmRentalPayment);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmRentalPayment_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmRentalPayment);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmRentalPayment_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmRentalPayment);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmRentalPayment());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmRentalPayment_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmRentalPayment();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmRentalPayment>(form);
        }
    }
}

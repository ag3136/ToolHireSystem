using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmReturnRentalTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmReturnRental();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmReturnRental_IsForm()
        {
            // Arrange
            var form = new FrmReturnRental();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmReturnRental_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmReturnRental);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmReturnRental_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmReturnRental);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmReturnRental_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmReturnRental);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmReturnRental_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmReturnRental);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmReturnRental());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmReturnRental_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmReturnRental();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmReturnRental>(form);
        }
    }
}

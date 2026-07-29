using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmProcessRentalTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmProcessRental();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmProcessRental_IsForm()
        {
            // Arrange
            var form = new FrmProcessRental();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmProcessRental_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmProcessRental);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmProcessRental_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmProcessRental);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmProcessRental_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmProcessRental);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmProcessRental_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmProcessRental);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmProcessRental());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmProcessRental_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmProcessRental();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmProcessRental>(form);
        }
    }
}

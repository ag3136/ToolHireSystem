using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmUpdateSupplyTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmUpdateSupply();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmUpdateSupply_IsForm()
        {
            // Arrange
            var form = new FrmUpdateSupply();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmUpdateSupply_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmUpdateSupply);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmUpdateSupply_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmUpdateSupply);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmUpdateSupply_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmUpdateSupply);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmUpdateSupply_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmUpdateSupply);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmUpdateSupply());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmUpdateSupply_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmUpdateSupply();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmUpdateSupply>(form);
        }
    }
}

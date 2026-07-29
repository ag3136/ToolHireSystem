using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmRemoveSupplyTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmRemoveSupply();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmRemoveSupply_IsForm()
        {
            // Arrange
            var form = new FrmRemoveSupply();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmRemoveSupply_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmRemoveSupply);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmRemoveSupply_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmRemoveSupply);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmRemoveSupply_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmRemoveSupply);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmRemoveSupply_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmRemoveSupply);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmRemoveSupply());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmRemoveSupply_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmRemoveSupply();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmRemoveSupply>(form);
        }
    }
}

using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmRevAnalTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmRevAnal();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmRevAnal_IsForm()
        {
            // Arrange
            var form = new FrmRevAnal();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmRevAnal_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmRevAnal);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmRevAnal_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmRevAnal);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmRevAnal_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmRevAnal);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmRevAnal_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmRevAnal);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmRevAnal());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmRevAnal_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmRevAnal();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmRevAnal>(form);
        }
    }
}

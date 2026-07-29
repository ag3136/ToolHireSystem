using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmCloseAccountTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmCloseAccount();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmCloseAccount_IsForm()
        {
            // Arrange
            var form = new FrmCloseAccount();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmCloseAccount_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmCloseAccount);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmCloseAccount_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmCloseAccount);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmCloseAccount_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmCloseAccount);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmCloseAccount_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmCloseAccount);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmCloseAccount());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmCloseAccount_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmCloseAccount();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmCloseAccount>(form);
        }
    }
}

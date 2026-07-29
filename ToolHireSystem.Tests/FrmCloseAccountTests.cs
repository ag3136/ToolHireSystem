using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmCloseAccTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmCloseAcc();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmCloseAcc_IsForm()
        {
            // Arrange
            var form = new FrmCloseAcc();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmCloseAcc_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmCloseAcc);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmCloseAcc_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmCloseAcc);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmCloseAcc_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmCloseAcc);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmCloseAcc_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmCloseAcc);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmCloseAcc());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmCloseAcc_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmCloseAcc();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmCloseAcc>(form);
        }
    }
}

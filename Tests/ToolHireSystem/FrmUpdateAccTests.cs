using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmUpdateAccTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmUpdateAcc();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmUpdateAcc_IsForm()
        {
            // Arrange
            var form = new FrmUpdateAcc();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmUpdateAcc_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmUpdateAcc);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmUpdateAcc_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmUpdateAcc);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmUpdateAcc_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmUpdateAcc);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmUpdateAcc_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmUpdateAcc);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmUpdateAcc());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmUpdateAcc_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmUpdateAcc();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmUpdateAcc>(form);
        }
    }
}

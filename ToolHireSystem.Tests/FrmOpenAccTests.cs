using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmOpenAccTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmOpenAcc();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmOpenAcc_IsForm()
        {
            // Arrange
            var form = new FrmOpenAcc();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmOpenAcc_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmOpenAcc);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmOpenAcc_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmOpenAcc);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmOpenAcc_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmOpenAcc);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmOpenAcc_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmOpenAcc);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmOpenAcc());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmOpenAcc_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmOpenAcc();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmOpenAcc>(form);
        }
    }
}

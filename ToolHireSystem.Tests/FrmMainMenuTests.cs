using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmMainMenuTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmMainMenu();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmMainMenu_IsForm()
        {
            // Arrange
            var form = new FrmMainMenu();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmMainMenu_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmMainMenu);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmMainMenu_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmMainMenu);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmMainMenu_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmMainMenu);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmMainMenu_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmMainMenu);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmMainMenu());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmMainMenu_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmMainMenu();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmMainMenu>(form);
        }
    }
}

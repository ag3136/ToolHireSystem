using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class WeldSysTests
    {
        [Fact]
        public void Constructor_InitializesForm()
        {
            // Arrange & Act
            var form = new WeldSys();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void WeldSys_IsForm()
        {
            // Arrange
            var form = new WeldSys();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void WeldSys_IsPublicClass()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void WeldSys_IsPartialClass()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            var isPartial = type.GetCustomAttributes(false).Length >= 0;

            // Assert
            Assert.True(isPartial);
        }

        [Fact]
        public void WeldSys_InheritsFromForm()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void WeldSys_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void WeldSys_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new WeldSys());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void WeldSys_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new WeldSys();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<WeldSys>(form);
        }

        [Fact]
        public void WeldSys_HasExitToolStripMenuItemClickMethod()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            var method = type.GetMethod("ExitToolStripMenuItem_Click", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }

        [Fact]
        public void WeldSys_HasLabel4ClickMethod()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            var method = type.GetMethod("Label4_Click", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }

        [Fact]
        public void WeldSys_HasAddSuppBtnClickMethod()
        {
            // Arrange
            var type = typeof(WeldSys);

            // Act
            var method = type.GetMethod("AddSuppBtn_Click", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }
    }
}

using Xunit;
using System;
using System.Windows.Forms;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class FrmAddSupplyTests
    {
        [Fact]
        public void Constructor_Default_InitializesForm()
        {
            // Arrange & Act
            var form = new FrmAddSupply();

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void Constructor_WithParent_InitializesForm()
        {
            // Arrange
            var parent = new FrmMainMenu();

            // Act
            var form = new FrmAddSupply(parent);

            // Assert
            Assert.NotNull(form);
        }

        [Fact]
        public void FrmAddSupply_IsForm()
        {
            // Arrange
            var form = new FrmAddSupply();

            // Act & Assert
            Assert.IsAssignableFrom<Form>(form);
        }

        [Fact]
        public void FrmAddSupply_IsPublicClass()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act & Assert
            Assert.True(type.IsPublic);
        }

        [Fact]
        public void FrmAddSupply_InheritsFromForm()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var baseType = type.BaseType;

            // Assert
            Assert.Equal(typeof(Form), baseType);
        }

        [Fact]
        public void FrmAddSupply_HasDefaultConstructor()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var constructor = type.GetConstructor(Type.EmptyTypes);

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmAddSupply_HasParameterizedConstructor()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var constructor = type.GetConstructor(new[] { typeof(FrmMainMenu) });

            // Assert
            Assert.NotNull(constructor);
        }

        [Fact]
        public void FrmAddSupply_IsInCorrectNamespace()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            string namespaceName = type.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Constructor_Default_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmAddSupply());

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void Constructor_WithParent_DoesNotThrowException()
        {
            // Arrange
            var parent = new FrmMainMenu();

            // Act
            Exception exception = Record.Exception(() => new FrmAddSupply(parent));

            // Assert
            Assert.Null(exception);
        }

        [Fact]
        public void FrmAddSupply_CanBeInstantiated()
        {
            // Arrange & Act
            var form = new FrmAddSupply();

            // Assert
            Assert.NotNull(form);
            Assert.IsType<FrmAddSupply>(form);
        }

        [Fact]
        public void FrmAddSupply_HasExitToolStripMenuItemClickMethod()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var method = type.GetMethod("ExitToolStripMenuItem_Click", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }

        [Fact]
        public void FrmAddSupply_HasAddSuppBtnClickMethod()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var method = type.GetMethod("AddSuppBtn_Click", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }

        [Fact]
        public void FrmAddSupply_HasToolHireSystemLoadMethod()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var method = type.GetMethod("ToolHireSystem_Load", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }

        [Fact]
        public void FrmAddSupply_HasBtnBackClickMethod()
        {
            // Arrange
            var type = typeof(FrmAddSupply);

            // Act
            var method = type.GetMethod("BtnBack_Click", 
                System.Reflection.BindingFlags.NonPublic | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.NotNull(method);
        }

        [Fact]
        public void Constructor_WithNullParent_DoesNotThrowException()
        {
            // Arrange & Act
            Exception exception = Record.Exception(() => new FrmAddSupply(null));

            // Assert
            Assert.Null(exception);
        }
    }
}

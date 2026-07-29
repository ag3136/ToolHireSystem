using Xunit;
using System;
using ToolHireSystem;

namespace ToolHireSystem.Tests
{
    public class ProgramTests
    {
        [Fact]
        public void Program_ClassExists()
        {
            // Arrange & Act
            var programType = typeof(Program);

            // Assert
            Assert.NotNull(programType);
        }

        [Fact]
        public void Program_IsStaticClass()
        {
            // Arrange
            var programType = typeof(Program);

            // Act & Assert
            Assert.True(programType.IsAbstract && programType.IsSealed);
        }

        [Fact]
        public void Program_HasMainMethod()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            var mainMethod = programType.GetMethod("Main", 
                System.Reflection.BindingFlags.Static | 
                System.Reflection.BindingFlags.NonPublic);

            // Assert
            Assert.NotNull(mainMethod);
        }

        [Fact]
        public void Program_MainMethod_IsStatic()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            var mainMethod = programType.GetMethod("Main", 
                System.Reflection.BindingFlags.Static | 
                System.Reflection.BindingFlags.NonPublic);

            // Assert
            Assert.NotNull(mainMethod);
            Assert.True(mainMethod.IsStatic);
        }

        [Fact]
        public void Program_MainMethod_ReturnsVoid()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            var mainMethod = programType.GetMethod("Main", 
                System.Reflection.BindingFlags.Static | 
                System.Reflection.BindingFlags.NonPublic);

            // Assert
            Assert.NotNull(mainMethod);
            Assert.Equal(typeof(void), mainMethod.ReturnType);
        }

        [Fact]
        public void Program_MainMethod_HasSTAThreadAttribute()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            var mainMethod = programType.GetMethod("Main", 
                System.Reflection.BindingFlags.Static | 
                System.Reflection.BindingFlags.NonPublic);
            var attributes = mainMethod?.GetCustomAttributes(typeof(STAThreadAttribute), false);

            // Assert
            Assert.NotNull(attributes);
            Assert.NotEmpty(attributes);
        }

        [Fact]
        public void Program_IsInCorrectNamespace()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            string namespaceName = programType.Namespace;

            // Assert
            Assert.Equal("ToolHireSystem", namespaceName);
        }

        [Fact]
        public void Program_HasNoPublicConstructor()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            var constructors = programType.GetConstructors(
                System.Reflection.BindingFlags.Public | 
                System.Reflection.BindingFlags.Instance);

            // Assert
            Assert.Empty(constructors);
        }

        [Fact]
        public void Program_HasNoPublicMethods()
        {
            // Arrange
            var programType = typeof(Program);

            // Act
            var publicMethods = programType.GetMethods(
                System.Reflection.BindingFlags.Public | 
                System.Reflection.BindingFlags.Static | 
                System.Reflection.BindingFlags.DeclaredOnly);

            // Assert
            Assert.Empty(publicMethods);
        }

        [Fact]
        public void Program_TypeIsNotNull()
        {
            // Arrange & Act
            var programType = typeof(Program);

            // Assert
            Assert.NotNull(programType);
        }
    }
}

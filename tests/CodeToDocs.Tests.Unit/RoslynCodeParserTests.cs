using CodeToDocs.Infrastructure.Services;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CodeToDocs.Tests.Unit;

public class RoslynCodeParserTests
{
    [Fact]
    public async Task ParseFileAsync_ShouldIdentifyClassesAndMethods()
    {
        // Arrange
        var parser = new RoslynCodeParser(); 
        var code = @"
            namespace TestNamespace;
            public class TestClass
            {
                public void TestMethod() { }
                public string TestProperty { get; set; }
            }";
        
        var tempFile = Path.GetTempFileName();
        await File.WriteAllTextAsync(tempFile, code);

        try 
        {
            // Act
            var result = await parser.ParseFileAsync(tempFile);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("TestClass", result.Name);
            Assert.Contains(result.Methods, m => m.Name == "TestMethod");
            Assert.Contains(result.Properties, p => p.Name == "TestProperty");
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }
}

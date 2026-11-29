using BlogApi.Services;

namespace BlogApi.Tests;

public class SlugGeneratorTests
{
    [Fact]
    public void Generate_TituloSimple_DevuelveMinusculasConGuiones()
    {
        // Arrange
        var title = "Mi Primer Post";

        // Act
        var slug = SlugGenerator.Generate(title);

        //Assert
        Assert.Equal("mi-primer-post", slug);
    }

    [Theory]
    [InlineData("Hola Mundo", "hola-mundo")]
    [InlineData("  espacios   extra   ", "espacios-extra")]
    [InlineData("¿Qué es C#?","que-es-c")]
    [InlineData("Año nuevo", "ano-nuevo")]
    [InlineData("uno -- dos", "uno-dos")]
    [InlineData("???????", "post")]
    public void Generate_VariosCasos_DevuelveSlugEsperado(string title, string expected)
    {
        var slug = SlugGenerator.Generate(title);

        Assert.Equal(expected, slug);
    }
}
using Books.Api.Services.Isbn;

namespace Books.Api.Tests;

public class IsbnValidatorTests
{
    [Theory]
    [InlineData("978-0-306-40615-7")]
    [InlineData("9780306406157")]
    [InlineData("978 0 306 40615 7")]
    [InlineData("9781861972712")]
    public void IsValid_WellFormedIsbn13_ReturnsTrue(string isbn)
    {
        Assert.True(IsbnValidator.IsValid(isbn));
    }

    [Theory]
    [InlineData("0-306-40615-2")]
    [InlineData("0306406152")]
    [InlineData("0-8044-2957-X")]
    [InlineData("0-8044-2957-x")]
    public void IsValid_WellFormedIsbn10_ReturnsTrue(string isbn)
    {
        Assert.True(IsbnValidator.IsValid(isbn));
    }

    [Theory]
    [InlineData("978-0-306-40615-8")]
    [InlineData("0-306-40615-3")]
    [InlineData("0-8044-2957-Y")]
    public void IsValid_WrongCheckDigit_ReturnsFalse(string isbn)
    {
        Assert.False(IsbnValidator.IsValid(isbn));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("978030640615")]
    [InlineData("97803064061577")]
    [InlineData("97803O6406157")]
    public void IsValid_WrongShape_ReturnsFalse(string? isbn)
    {
        Assert.False(IsbnValidator.IsValid(isbn));
    }

    [Fact]
    public void Normalize_StripsSeparatorsAndUpperCasesCheckCharacter()
    {
        Assert.Equal("080442957X", IsbnValidator.Normalize("0-8044-2957-x"));
        Assert.Equal("9780306406157", IsbnValidator.Normalize("978 0-306 40615-7"));
    }
}

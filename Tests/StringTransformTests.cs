namespace OpenRentChallenge.Tests;

public class StringTransformTests
{
    // Tests the full combined output
    [Theory]
    [InlineData("nepo",  "openerent")]
    [InlineData("hello", "olleherent")]
    [InlineData("",      "")]
    public void Transform_ReturnsExpectedOutput(string input, string expected)
    {
        var result = StringTransformer.Transform(input);
        Assert.Equal(expected, result);
    }

    // Requirement 1: reverse
    [Theory]
    [InlineData("nepo",  "open")]
    [InlineData("hello", "olleh")]
    public void Reverse_ReturnsReversedString(string input, string expected)
    {
        var result = StringTransformer.Reverse(input);
        Assert.Equal(expected, result);
    }

    // Requirement 2: earliest character in the alphabet
    [Theory]
    [InlineData("nepo",  'e')]
    [InlineData("hello", 'e')]
    public void EarliestChar_ReturnsCorrectChar(string input, char expected)
    {
        var result = StringTransformer.EarliestChar(input);
        Assert.Equal(expected, result);
    }

    // Requirement 3: vowel suffix
    [Theory]
    [InlineData("nepo",  "rent")] // has 2 vowels
    [InlineData("aeiou", "open")] // has 5 vowels
    public void VowelSuffix_ReturnsCorrectSuffix(string input, string expected)
    {
        var result = StringTransformer.VowelSuffix(input);
        Assert.Equal(expected, result);
    }
}
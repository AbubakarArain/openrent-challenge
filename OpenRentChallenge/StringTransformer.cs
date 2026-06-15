namespace OpenRentChallenge;

public static class StringTransformer
{
    // Approach: I used LINQ as it reflects how I would normally write this day to day.
    // Input converted to lowercase upfront to avoid handling casing in each method separately.
    // 0 vowels returns "rent" as the spec made no exception for zero and 0 is mathematically even.
    // Google referenced for LINQ syntax during implementation.

    public static string Transform(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var inputLower  = input.ToLower();
        var reversed    = Reverse(inputLower); 
        var earliest    = EarliestChar(inputLower).ToString();
        var vowelSuffix = VowelSuffix(inputLower);

        return reversed + earliest + vowelSuffix;
    }

    // Requirement 1: reverse the string
    public static string Reverse(string input)
    {
        return new string(input.Reverse().ToArray());
    }

    // Requirement 2: find the earliest character in the alphabet
    public static char EarliestChar(string input)
    {
        return input.Min();
    }

    // Requirement 3: count vowels (a e i o u) - "open" if odd, "rent" if even
    public static string VowelSuffix(string input)
    {
        var vowels = "aeiou";
        var count  = input.Count(letter => vowels.Contains(letter));

        return count % 2 != 0 ? "open" : "rent";
    }
}
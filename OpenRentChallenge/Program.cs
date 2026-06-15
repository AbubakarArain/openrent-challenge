using OpenRentChallenge;

string[] testInputs = { "nepo", "hello" };

foreach (var input in testInputs)
{
    var inputLower = input.ToLower();

    Console.WriteLine($"Input:         \"{input}\"");
    Console.WriteLine($"  Reversed:      {StringTransformer.Reverse(inputLower)}");
    Console.WriteLine($"  Earliest char: {StringTransformer.EarliestChar(inputLower)}");
    Console.WriteLine($"  Vowel suffix:  {StringTransformer.VowelSuffix(inputLower)}");
    Console.WriteLine($"  Output:        {StringTransformer.Transform(input)}");
    Console.WriteLine();
}
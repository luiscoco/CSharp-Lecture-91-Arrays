int[] numbers = { 10, 20, 30, 40 };

Console.WriteLine("This array has 4 elements.");
Console.WriteLine("Valid indexes are 0, 1, 2, and 3.");

Console.Write("Enter an index to read: ");
string? input = Console.ReadLine();

if (int.TryParse(input, out int requestedIndex))
{
    // IndexOutOfRangeException happens when code tries to read an index
    // that is less than 0 or greater than the last valid index.
    if (requestedIndex >= 0 && requestedIndex < numbers.Length)
    {
        Console.WriteLine($"Value at index {requestedIndex}: {numbers[requestedIndex]}");
    }
    else
    {
        Console.WriteLine("That index is outside the valid range, so it was not read.");
    }
}
else
{
    Console.WriteLine("That was not a valid integer index.");
}

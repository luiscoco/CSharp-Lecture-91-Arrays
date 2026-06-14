int[] numbers = { 5, 10, 15, 20, 25 };

Console.WriteLine("Normal order:");
for (int index = 0; index < numbers.Length; index++)
{
    Console.WriteLine(numbers[index]);
}

Console.WriteLine();
Console.WriteLine("Reverse display order:");

// This does not modify the array.
// It only reads the same values starting from the last index.
for (int index = numbers.Length - 1; index >= 0; index--)
{
    Console.WriteLine(numbers[index]);
}

int[] sourceNumbers = { 3, 6, 9, 12, 15 };
int[] destinationNumbers = new int[sourceNumbers.Length];

// Arrays are reference types, but this loop copies the actual elements.
// Each value from the source array is placed into the same index in the destination array.
for (int index = 0; index < sourceNumbers.Length; index++)
{
    destinationNumbers[index] = sourceNumbers[index];
}

Console.WriteLine("Source array:");
for (int index = 0; index < sourceNumbers.Length; index++)
{
    Console.WriteLine(sourceNumbers[index]);
}

Console.WriteLine();
Console.WriteLine("Destination array:");
for (int index = 0; index < destinationNumbers.Length; index++)
{
    Console.WriteLine(destinationNumbers[index]);
}

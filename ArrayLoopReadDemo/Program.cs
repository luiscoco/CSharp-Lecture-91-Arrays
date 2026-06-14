int[] numbers = { 12, 25, 7, 40, 18, 33 };

Console.WriteLine("Reading array elements with a loop:");

// Loops are commonly used with arrays because arrays often contain many values.
// The loop index can also be used as the array index.
for (int index = 0; index < numbers.Length; index++)
{
    Console.WriteLine($"Index {index} = {numbers[index]}");
}

Console.WriteLine($"Total number of elements: {numbers.Length}");

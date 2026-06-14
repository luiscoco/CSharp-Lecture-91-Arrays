// An array is a fixed-size collection of values.
// All values in this array must be integers because the type is int[].
int[] numbers = new int[5];

// Each position in an array has an index.
// Indexes start at 0, so this array has indexes 0, 1, 2, 3, and 4.
numbers[0] = 10;
numbers[1] = 20;
numbers[2] = 30;
numbers[3] = 40;
numbers[4] = 50;

Console.WriteLine("Array values:");

// We can read each value directly by using its index.
Console.WriteLine(numbers[0]);
Console.WriteLine(numbers[1]);
Console.WriteLine(numbers[2]);
Console.WriteLine(numbers[3]);
Console.WriteLine(numbers[4]);

// Length tells us how many elements the array can hold.
Console.WriteLine($"Array length: {numbers.Length}");

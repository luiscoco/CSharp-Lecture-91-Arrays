int[] numbers = { 42, 17, 89, 3, 56, 24, 91, 8 };

// Start by assuming the first value is both the smallest and largest.
int minimum = numbers[0];
int maximum = numbers[0];

for (int index = 1; index < numbers.Length; index++)
{
    // If the current value is smaller than our saved minimum, replace it.
    if (numbers[index] < minimum)
    {
        minimum = numbers[index];
    }

    // If the current value is larger than our saved maximum, replace it.
    if (numbers[index] > maximum)
    {
        maximum = numbers[index];
    }
}

Console.WriteLine($"Minimum value: {minimum}");
Console.WriteLine($"Maximum value: {maximum}");

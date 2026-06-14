int[] numbers = { 4, 7, 10, 13, 22, 35, 46, 51, 68, 79 };
int evenCount = 0;
int oddCount = 0;

for (int index = 0; index < numbers.Length; index++)
{
    // The modulo operator (%) gives the remainder after division.
    // If a number divided by 2 has remainder 0, the number is even.
    if (numbers[index] % 2 == 0)
    {
        Console.WriteLine($"{numbers[index]} is even");
        evenCount++;
    }
    else
    {
        Console.WriteLine($"{numbers[index]} is odd");
        oddCount++;
    }
}

Console.WriteLine($"Even count: {evenCount}");
Console.WriteLine($"Odd count: {oddCount}");

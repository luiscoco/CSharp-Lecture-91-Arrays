int[] testScores = { 85, 92, 78, 90, 88 };
int sum = 0;

Console.WriteLine("Test scores:");

for (int index = 0; index < testScores.Length; index++)
{
    Console.WriteLine(testScores[index]);

    // Accumulation means adding each value to a running total.
    sum += testScores[index];
}

// Use double so the average can include decimal places.
double average = (double)sum / testScores.Length;

Console.WriteLine($"Sum: {sum}");
Console.WriteLine($"Average: {average:F2}");

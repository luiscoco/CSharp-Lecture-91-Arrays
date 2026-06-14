const int NumberOfDays = 5;

// Use descriptive variable names so the purpose of the array is clear.
int[] dailyStepCounts = new int[NumberOfDays] { 6500, 7200, 8100, 5900, 9000 };

Console.WriteLine("Daily step counts:");

// Prefer Length instead of typing a number like 5 in the loop condition.
// This keeps the loop correct if the array size changes later.
for (int index = 0; index < dailyStepCounts.Length; index++)
{
    Console.WriteLine($"Index {index}: {dailyStepCounts[index]} steps");
}

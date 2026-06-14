Console.WriteLine("Stage 1: Declare an array");

// An array lets us store several values of the same type in one variable.
// This array can hold exactly 5 integer values.
int[] scores = new int[5];
Console.WriteLine("Created an integer array with 5 positions.");

Console.WriteLine();
Console.WriteLine("Stage 2: Assign values");

// We assign values by choosing an index.
// Remember: array indexes start at 0.
scores[0] = 80;
scores[1] = 95;
scores[2] = 72;
scores[3] = 88;
scores[4] = 91;
Console.WriteLine("Values have been stored in the array.");

Console.WriteLine();
Console.WriteLine("Stage 3: Read values by index");
Console.WriteLine($"The first score is {scores[0]}.");
Console.WriteLine($"The second score is {scores[1]}.");

Console.WriteLine();
Console.WriteLine("Stage 4: Loop through all elements");

// A loop is helpful because it can visit every array element.
for (int index = 0; index < scores.Length; index++)
{
    Console.WriteLine($"Index {index}: {scores[index]}");
}

Console.WriteLine();
Console.WriteLine("Stage 5: Calculate sum");

int sum = 0;
for (int index = 0; index < scores.Length; index++)
{
    // Add the current score to the running total.
    sum += scores[index];
}
Console.WriteLine($"The total score is {sum}.");

Console.WriteLine();
Console.WriteLine("Stage 6: Find max value");

int maxScore = scores[0];
for (int index = 1; index < scores.Length; index++)
{
    // If the current score is bigger than maxScore, it becomes the new max.
    if (scores[index] > maxScore)
    {
        maxScore = scores[index];
    }
}

Console.WriteLine($"The highest score is {maxScore}.");

double[] temperatures = new double[7];
double total = 0;

Console.WriteLine("Enter 7 daily temperatures.");

for (int index = 0; index < temperatures.Length; index++)
{
    bool validTemperatureEntered = false;

    while (!validTemperatureEntered)
    {
        Console.Write($"Day {index + 1}: ");
        string? input = Console.ReadLine();

        if (double.TryParse(input, out double temperature))
        {
            temperatures[index] = temperature;
            validTemperatureEntered = true;
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }
}

double highest = temperatures[0];
double lowest = temperatures[0];

Console.WriteLine();
Console.WriteLine("Recorded temperatures:");

for (int index = 0; index < temperatures.Length; index++)
{
    Console.WriteLine($"Day {index + 1}: {temperatures[index]}");

    total += temperatures[index];

    if (temperatures[index] > highest)
    {
        highest = temperatures[index];
    }

    if (temperatures[index] < lowest)
    {
        lowest = temperatures[index];
    }
}

double average = total / temperatures.Length;

Console.WriteLine($"Highest temperature: {highest}");
Console.WriteLine($"Lowest temperature: {lowest}");
Console.WriteLine($"Average temperature: {average:F2}");

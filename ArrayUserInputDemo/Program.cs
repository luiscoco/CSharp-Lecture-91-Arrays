int[] numbers = new int[5];

Console.WriteLine("Please enter 5 numbers.");

// This loop fills the array one position at a time.
for (int index = 0; index < numbers.Length; index++)
{
    bool validNumberEntered = false;

    // Keep asking until the user enters a valid integer.
    while (!validNumberEntered)
    {
        Console.Write($"Number {index + 1}: ");
        string? input = Console.ReadLine();

        // int.TryParse checks whether the text can be converted to an integer.
        // It prevents the program from crashing if the input is invalid.
        if (int.TryParse(input, out int number))
        {
            numbers[index] = number;
            validNumberEntered = true;
        }
        else
        {
            Console.WriteLine("That was not a valid whole number. Please try again.");
        }
    }
}

Console.WriteLine();
Console.WriteLine("You entered:");

// This loop reads and prints each value stored in the array.
for (int index = 0; index < numbers.Length; index++)
{
    Console.WriteLine($"Index {index} = {numbers[index]}");
}

string[] months =
{
    "January", "February", "March", "April", "May", "June",
    "July", "August", "September", "October", "November", "December"
};

Console.Write("Enter a month number from 1 to 12: ");
string? input = Console.ReadLine();

if (int.TryParse(input, out int monthNumber) && monthNumber >= 1 && monthNumber <= 12)
{
    // Arrays use zero-based indexing.
    // Month 1 is stored at index 0, so we subtract 1.
    int monthIndex = monthNumber - 1;
    Console.WriteLine($"Month {monthNumber} is {months[monthIndex]}.");
}
else
{
    Console.WriteLine("Please enter a valid number from 1 to 12.");
}

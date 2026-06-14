string[] products = { "Laptop", "Mouse", "Keyboard", "Monitor", "Printer" };
bool found = false;
int foundIndex = -1;

Console.Write("Enter a product name to search for: ");
string? searchText = Console.ReadLine();

// Search each array element one by one.
for (int index = 0; index < products.Length; index++)
{
    // StringComparison.OrdinalIgnoreCase makes the search case-insensitive.
    if (string.Equals(products[index], searchText, StringComparison.OrdinalIgnoreCase))
    {
        found = true;
        foundIndex = index;
        break;
    }
}

if (found)
{
    Console.WriteLine($"Product found at index {foundIndex}.");
}
else
{
    Console.WriteLine("Product was not found.");
}

string[] productNames = { "Pencils", "Notebooks", "Erasers", "Markers", "Folders" };
int[] quantities = { 120, 75, 200, 45, 90 };

int totalQuantity = 0;
int highestQuantityIndex = 0;

Console.WriteLine("Inventory:");

for (int index = 0; index < productNames.Length; index++)
{
    Console.WriteLine($"{productNames[index]}: {quantities[index]}");

    // Add this product quantity to the total.
    totalQuantity += quantities[index];

    // Keep track of the index with the highest quantity.
    if (quantities[index] > quantities[highestQuantityIndex])
    {
        highestQuantityIndex = index;
    }
}

Console.WriteLine();
Console.WriteLine($"Total quantity: {totalQuantity}");
Console.WriteLine($"Highest quantity: {productNames[highestQuantityIndex]} with {quantities[highestQuantityIndex]} items");

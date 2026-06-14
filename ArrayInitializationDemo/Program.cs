// Arrays have a fixed size after they are created.
// If an array is created with 3 elements, it cannot grow to 4 elements later.

// 1. Declare the array first, then assign it later.
string[] firstGroup;
firstGroup = new string[3] { "Ana", "Ben", "Carlos" };

// 2. Create the array and give it values in one line.
string[] secondGroup = { "Diana", "Elena", "Farid" };

// 3. Use new[] and let C# infer that this is a string array.
string[] thirdGroup = new[] { "Grace", "Hugo", "Iris" };

Console.WriteLine("First group:");
for (int index = 0; index < firstGroup.Length; index++)
{
    Console.WriteLine(firstGroup[index]);
}

Console.WriteLine();
Console.WriteLine("Second group:");
for (int index = 0; index < secondGroup.Length; index++)
{
    Console.WriteLine(secondGroup[index]);
}

Console.WriteLine();
Console.WriteLine("Third group:");
for (int index = 0; index < thirdGroup.Length; index++)
{
    Console.WriteLine(thirdGroup[index]);
}

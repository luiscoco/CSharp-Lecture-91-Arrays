int[] firstNumbers = { 1, 2, 3, 4, 5 };
int[] secondNumbers = { 1, 2, 3, 4, 5 };
bool areEqual = true;

// Arrays must have the same length before their contents can match.
if (firstNumbers.Length != secondNumbers.Length)
{
    areEqual = false;
}
else
{
    // Compare the values at each matching index.
    for (int index = 0; index < firstNumbers.Length; index++)
    {
        if (firstNumbers[index] != secondNumbers[index])
        {
            areEqual = false;
            break;
        }
    }
}

if (areEqual)
{
    Console.WriteLine("The arrays are equal by content.");
}
else
{
    Console.WriteLine("The arrays are not equal by content.");
}

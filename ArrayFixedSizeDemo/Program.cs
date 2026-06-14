int[] smallArray = new int[3];
smallArray[0] = 100;
smallArray[1] = 200;
smallArray[2] = 300;

Console.WriteLine("Original array:");
for (int index = 0; index < smallArray.Length; index++)
{
    Console.WriteLine(smallArray[index]);
}

// Arrays have a fixed size.
// The following line would cause an error because index 3 does not exist:
// smallArray[3] = 400;

// To store more values, we create a new larger array.
int[] largerArray = new int[4];

// Copy the original values into the larger array.
for (int index = 0; index < smallArray.Length; index++)
{
    largerArray[index] = smallArray[index];
}

// Now the new array has room for one more value.
largerArray[3] = 400;

Console.WriteLine();
Console.WriteLine("Larger array after manual copy:");
for (int index = 0; index < largerArray.Length; index++)
{
    Console.WriteLine(largerArray[index]);
}

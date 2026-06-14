# Lecture 91: Arrays Practice Projects

This folder contains 20 beginner-friendly C# console applications about arrays.

Each project is in its own folder and can be opened or run separately. The examples are designed for students who are learning that arrays store multiple values of the same type in a fixed-size collection.

## How to Run a Project

Open a terminal in this folder, then run one project like this:

```powershell
dotnet run --project ArrayBasicsDemo
```

Replace `ArrayBasicsDemo` with the project folder you want to run.

Example:

```powershell
dotnet run --project ArrayInventoryTracker
```

## Project Overview

| # | Project | Main Concept |
|---|---------|--------------|
| 1 | `ArrayBasicsDemo` | Create an array, assign values, read by index |
| 2 | `ArrayInitializationDemo` | Different ways to initialize arrays |
| 3 | `ArrayLoopReadDemo` | Use a `for` loop to read array values |
| 4 | `ArrayUserInputDemo` | Store user input in an array |
| 5 | `ArraySumAverageDemo` | Calculate sum and average |
| 6 | `ArrayMinMaxDemo` | Find minimum and maximum manually |
| 7 | `ArraySearchDemo` | Search for a value inside an array |
| 8 | `ArrayReverseOutputDemo` | Print an array in reverse order |
| 9 | `ArrayEvenOddCounterDemo` | Count even and odd numbers |
| 10 | `ArrayFixedSizeDemo` | Demonstrate fixed-size arrays |
| 11 | `ArrayCopyDemo` | Copy one array into another |
| 12 | `ArrayComparisonDemo` | Compare arrays element by element |
| 13 | `ArrayCalendarDemo` | Use array indexes with month names |
| 14 | `ArrayIndexSafetyDemo` | Avoid index out of range errors |
| 15 | `ArrayGradeBookDemo` | Use parallel arrays |
| 16 | `ArrayBestPracticesDemo` | Clean formatting and naming |
| 17 | `ArrayInventoryTracker` | Inventory tracker using arrays |
| 18 | `ArrayTemperatureRecorder` | Record temperatures and calculate stats |
| 19 | `ArrayQuizChecker` | Compare quiz answers |
| 20 | `ArrayGuidedLearningProject` | Step-by-step guided array lesson |

## 1. ArrayBasicsDemo

This project introduces arrays as fixed-size collections. Students manually assign values and read them using direct index access.

Key snippet:

```csharp
int[] numbers = new int[5];

numbers[0] = 10;
numbers[1] = 20;
numbers[2] = 30;
numbers[3] = 40;
numbers[4] = 50;

Console.WriteLine(numbers[0]);
Console.WriteLine($"Array length: {numbers.Length}");
```

Important idea: array indexes start at `0`, not `1`.

## 2. ArrayInitializationDemo

This project shows different ways to create and initialize arrays.

Key snippet:

```csharp
string[] firstGroup;
firstGroup = new string[3] { "Ana", "Ben", "Carlos" };

string[] secondGroup = { "Diana", "Elena", "Farid" };

string[] thirdGroup = new[] { "Grace", "Hugo", "Iris" };
```

Important idea: once an array is created, its size cannot change.

## 3. ArrayLoopReadDemo

This project teaches why loops are useful with arrays.

Key snippet:

```csharp
int[] numbers = { 12, 25, 7, 40, 18, 33 };

for (int index = 0; index < numbers.Length; index++)
{
    Console.WriteLine($"Index {index} = {numbers[index]}");
}
```

Important idea: `numbers.Length` helps the loop stop at the correct place.

## 4. ArrayUserInputDemo

This project stores values entered by the user into an integer array.

Key snippet:

```csharp
int[] numbers = new int[5];

for (int index = 0; index < numbers.Length; index++)
{
    Console.Write($"Number {index + 1}: ");
    string? input = Console.ReadLine();

    if (int.TryParse(input, out int number))
    {
        numbers[index] = number;
    }
}
```

Important idea: `int.TryParse` helps prevent crashes when the user types invalid input.

## 5. ArraySumAverageDemo

This project calculates the total and average of array values.

Key snippet:

```csharp
int[] testScores = { 85, 92, 78, 90, 88 };
int sum = 0;

for (int index = 0; index < testScores.Length; index++)
{
    sum += testScores[index];
}

double average = (double)sum / testScores.Length;
```

Important idea: accumulation means keeping a running total.

## 6. ArrayMinMaxDemo

This project finds the smallest and largest values without using LINQ.

Key snippet:

```csharp
int minimum = numbers[0];
int maximum = numbers[0];

for (int index = 1; index < numbers.Length; index++)
{
    if (numbers[index] < minimum)
    {
        minimum = numbers[index];
    }

    if (numbers[index] > maximum)
    {
        maximum = numbers[index];
    }
}
```

Important idea: compare each value with the best value found so far.

## 7. ArraySearchDemo

This project searches for a product name inside a string array.

Key snippet:

```csharp
for (int index = 0; index < products.Length; index++)
{
    if (string.Equals(products[index], searchText, StringComparison.OrdinalIgnoreCase))
    {
        found = true;
        foundIndex = index;
        break;
    }
}
```

Important idea: a loop can check each element until the value is found.

## 8. ArrayReverseOutputDemo

This project prints an array normally, then prints it in reverse order without changing the array.

Key snippet:

```csharp
for (int index = numbers.Length - 1; index >= 0; index--)
{
    Console.WriteLine(numbers[index]);
}
```

Important idea: reverse display order is different from modifying the actual array.

## 9. ArrayEvenOddCounterDemo

This project counts even and odd numbers.

Key snippet:

```csharp
if (numbers[index] % 2 == 0)
{
    evenCount++;
}
else
{
    oddCount++;
}
```

Important idea: `%` gives the remainder. A number is even when `number % 2 == 0`.

## 10. ArrayFixedSizeDemo

This project demonstrates that arrays cannot grow after creation.

Key snippet:

```csharp
int[] smallArray = new int[3];

// smallArray[3] = 400; // This would be invalid.

int[] largerArray = new int[4];

for (int index = 0; index < smallArray.Length; index++)
{
    largerArray[index] = smallArray[index];
}
```

Important idea: to store more elements, create a new larger array and copy the values.

## 11. ArrayCopyDemo

This project copies values from one array into another.

Key snippet:

```csharp
int[] sourceNumbers = { 3, 6, 9, 12, 15 };
int[] destinationNumbers = new int[sourceNumbers.Length];

for (int index = 0; index < sourceNumbers.Length; index++)
{
    destinationNumbers[index] = sourceNumbers[index];
}
```

Important idea: this copies each value individually.

## 12. ArrayComparisonDemo

This project compares two arrays by content.

Key snippet:

```csharp
bool areEqual = true;

for (int index = 0; index < firstNumbers.Length; index++)
{
    if (firstNumbers[index] != secondNumbers[index])
    {
        areEqual = false;
        break;
    }
}
```

Important idea: arrays are equal by content only when every matching index has the same value.

## 13. ArrayCalendarDemo

This project uses an array of month names and lets the user choose a month number.

Key snippet:

```csharp
string[] months = { "January", "February", "March", "April" };

int monthIndex = monthNumber - 1;
Console.WriteLine(months[monthIndex]);
```

Important idea: users usually count from `1`, but arrays start at index `0`.

## 14. ArrayIndexSafetyDemo

This project teaches how to safely check an index before reading from an array.

Key snippet:

```csharp
if (requestedIndex >= 0 && requestedIndex < numbers.Length)
{
    Console.WriteLine(numbers[requestedIndex]);
}
else
{
    Console.WriteLine("That index is outside the valid range.");
}
```

Important idea: checking bounds prevents `IndexOutOfRangeException`.

## 15. ArrayGradeBookDemo

This project uses two arrays together: one for names and one for grades.

Key snippet:

```csharp
string[] studentNames = { "Ana", "Ben", "Carlos", "Diana", "Elena" };
int[] studentGrades = { 90, 84, 76, 95, 88 };

for (int index = 0; index < studentNames.Length; index++)
{
    Console.WriteLine($"{studentNames[index]}: {studentGrades[index]}");
}
```

Important idea: parallel arrays use the same index to connect related data.

## 16. ArrayBestPracticesDemo

This project shows clean beginner coding habits.

Key snippet:

```csharp
const int NumberOfDays = 5;
int[] dailyStepCounts = new int[NumberOfDays] { 6500, 7200, 8100, 5900, 9000 };

for (int index = 0; index < dailyStepCounts.Length; index++)
{
    Console.WriteLine($"Index {index}: {dailyStepCounts[index]} steps");
}
```

Important idea: use descriptive names and `Length` instead of hard-coded loop limits.

## 17. ArrayInventoryTracker

This challenge project tracks product quantities.

Key snippet:

```csharp
string[] productNames = { "Pencils", "Notebooks", "Erasers", "Markers", "Folders" };
int[] quantities = { 120, 75, 200, 45, 90 };

int totalQuantity = 0;
int highestQuantityIndex = 0;

for (int index = 0; index < productNames.Length; index++)
{
    totalQuantity += quantities[index];

    if (quantities[index] > quantities[highestQuantityIndex])
    {
        highestQuantityIndex = index;
    }
}
```

Important idea: arrays can be used to build simple real-world programs.

## 18. ArrayTemperatureRecorder

This challenge project records 7 temperatures and calculates highest, lowest, and average.

Key snippet:

```csharp
double highest = temperatures[0];
double lowest = temperatures[0];
double total = 0;

for (int index = 0; index < temperatures.Length; index++)
{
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
```

Important idea: one loop can calculate several results.

## 19. ArrayQuizChecker

This challenge project compares correct quiz answers with a student's answers.

Key snippet:

```csharp
char[] correctAnswers = { 'A', 'C', 'B', 'D', 'A' };
char[] studentAnswers = { 'A', 'B', 'B', 'D', 'C' };

for (int index = 0; index < correctAnswers.Length; index++)
{
    if (studentAnswers[index] == correctAnswers[index])
    {
        correctCount++;
    }
}
```

Important idea: arrays make it easy to compare related values in order.

## 20. ArrayGuidedLearningProject

This project is a complete guided lesson in one console application.

It covers:

- Declaring an array
- Assigning values
- Reading by index
- Looping through elements
- Calculating a sum
- Finding the maximum value

Key snippet:

```csharp
int[] scores = new int[5];

scores[0] = 80;
scores[1] = 95;
scores[2] = 72;
scores[3] = 88;
scores[4] = 91;

int sum = 0;
for (int index = 0; index < scores.Length; index++)
{
    sum += scores[index];
}
```

Important idea: this project brings together the main array skills from the lesson.

## Suggested Student Exercises

After running the projects, students can try these changes:

1. Change the sample values in each array and predict the output before running the program.
2. Add one more value to an array by increasing its size and updating the loop if needed.
3. Modify one project to ask the user for values instead of using hard-coded sample data.
4. Add a new calculation, such as counting values greater than a chosen number.
5. Rewrite one project using a different data type, such as `double`, `char`, or `string`.

## Key Array Reminders

- Arrays store multiple values in one variable.
- All values in an array must be the same type.
- Array indexes start at `0`.
- The last valid index is always `array.Length - 1`.
- Arrays have a fixed size after they are created.
- Loops and arrays are commonly used together.

string[] studentNames = { "Ana", "Ben", "Carlos", "Diana", "Elena" };
int[] studentGrades = { 90, 84, 76, 95, 88 };
int totalGrade = 0;

Console.WriteLine("Grade book:");

// These are parallel arrays.
// The name at index 0 belongs with the grade at index 0, and so on.
for (int index = 0; index < studentNames.Length; index++)
{
    Console.WriteLine($"{studentNames[index]}: {studentGrades[index]}");
    totalGrade += studentGrades[index];
}

double average = (double)totalGrade / studentGrades.Length;
Console.WriteLine($"Class average: {average:F2}");

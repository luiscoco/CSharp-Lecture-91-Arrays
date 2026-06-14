// Arrays are useful when we need to store multiple related values of the same type.
// Here, each char stores one quiz answer.
char[] correctAnswers = { 'A', 'C', 'B', 'D', 'A' };
char[] studentAnswers = { 'A', 'B', 'B', 'D', 'C' };
int correctCount = 0;

for (int index = 0; index < correctAnswers.Length; index++)
{
    if (studentAnswers[index] == correctAnswers[index])
    {
        correctCount++;
        Console.WriteLine($"Question {index + 1}: Correct");
    }
    else
    {
        Console.WriteLine($"Question {index + 1}: Incorrect");
    }
}

double percentage = (double)correctCount / correctAnswers.Length * 100;

Console.WriteLine($"Correct answers: {correctCount} out of {correctAnswers.Length}");
Console.WriteLine($"Score: {percentage:F0}%");

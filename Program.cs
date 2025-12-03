// Method that processes numbers based on a condition
void ProcessNumbers(int[] numbers, Func<int, bool> condition)
{
    foreach (int number in numbers)
    {
        if (condition(number))
        {
            Console.Write($"{number} ");
        }
    }
    Console.WriteLine(); // Add a new line after printing
}

// Sample array of numbers
int[] numbers = { 5, 12, 8, 15, 7, 20, 3, 18, 11, 6 };

Console.WriteLine("Original numbers:");
foreach (int num in numbers)
{
    Console.Write($"{num} ");
}
Console.WriteLine("\n");

// Print only even numbers using a Func delegate
Console.WriteLine("Even numbers:");
ProcessNumbers(numbers, (num) => num % 2 == 0);

// Print only numbers greater than 10 using a Func delegate
Console.WriteLine("Numbers greater than 10:");
ProcessNumbers(numbers, (num) => num > 10);

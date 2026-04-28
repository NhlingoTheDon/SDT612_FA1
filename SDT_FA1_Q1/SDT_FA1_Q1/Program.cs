using System;

class MarKProgram
{

    static void Main(string[] args)
    {

        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        double[] marks = new double[3];
        for (int i = 1; i <= 3; i++)
        {

            while (true)
            {
                try
                {
                    Console.Write($"Enter mark for Subject {i}: ");

                    string input = Console.ReadLine();
                    double mark = Convert.ToDouble(input);
                    marks[i - 1] = mark;

                    break; // Exit the loop if conversion is successful

                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");

                }
            }
        }

        double total = marks[0] + marks[1] + marks[2];
        double average = total / 3;
        string result = average >= 50 ? "PASS" : "FAIL";

        Console.WriteLine("\n==== STUDENT RESULTS ====");
        Console.WriteLine($"Student Name: {name}");
        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Average Marks: {average:F2}");
        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Result Issued At: {DateTime.Now:dd MMM yyyy HH:mm:ss}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
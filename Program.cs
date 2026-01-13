// See https://aka.ms/new-console-template for more information
// using System.ComponentModel.DataAnnotations;

// int[] number = new int[5];

// number[0] = 10;
// number[1] = 20;
// number[2] = 30;
// number[3] = 40;
// number[4] = 50;

// for (int i = 0; i < number.Length; i++)
// {
//     Console.WriteLine("Element at index " + i + " : " + number[i]);
// }


// Array.Sort(number);

// Array.Reverse(number);


// for (int i = 0; i < number.Length; i++)
// {
//     Console.WriteLine("Element at index " + i + " : " + number[i]);
// }

// int index = Array.IndexOf(number, 10);
// Console.WriteLine(index);

// Case study: Using Arrays to Manage Student Grades

class Program
{
    static void Main(string[] args)
    {
        int[,] marks = new int[3, 4]
        {
            { 85, 78, 90, 88 }, 
            { 72, 80, 75, 70 }, 
            { 95, 92, 88, 91 }  
        };

        int students = marks.GetLength(0);
        int subjects = marks.GetLength(1);

        Console.WriteLine("Average marks of each student:");
        for (int i = 0; i < students; i++)
        {
            int sum = 0;
            for (int j = 0; j < subjects; j++)
            {
                sum += marks[i, j];
            }
            Console.WriteLine($"Student {i + 1}: {(double)sum / subjects}");
        }

        Console.WriteLine("\nAverage marks of each subject:");
        for (int j = 0; j < subjects; j++)
        {
            int sum = 0;
            for (int i = 0; i < students; i++)
            {
                sum += marks[i, j];
            }
            Console.WriteLine($"Subject {j + 1}: {(double)sum / students}");
        }

        int highest = marks[0, 0];
        int lowest = marks[0, 0];

        for (int i = 0; i < students; i++)
        {
            for (int j = 0; j < subjects; j++)
            {
                if (marks[i, j] > highest)
                    highest = marks[i, j];

                if (marks[i, j] < lowest)
                    lowest = marks[i, j];
            }
        }

        Console.WriteLine($"\nHighest mark in class: {highest}");
        Console.WriteLine($"Lowest mark in class: {lowest}");
    }
}

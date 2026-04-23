using System;
using System.Collections.Generic;
using System.Linq;

namespace Task4Final
{
    // Class represents the blueprint for student data
    class Student
    {
        // Instance fields
        public string name;
        public int age;
        public double grade;

        // Constant: Shared across all instances, fixed at compile-time
        public const string universityName = "Yarmouk University";

        // Static member: Belongs to the class itself, used to track global state
        public static int studentCount = 0;

        public Student(string name, int age, double grade)
        {
            this.name = name;
            this.age = age;
            this.grade = grade;
            // Incrementing static counter every time a new instance is initialized
            studentCount++;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Uni: {universityName} | Name: {name} | Age: {age} | Grade: {grade}");
        }

        public void UpdateGrade(double newGrade)
        {
            this.grade = newGrade;
        }

        public bool IsPassed()
        {
            // Business logic for passing threshold
            return grade >= 50;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // --- Part 1: OOP Implementation ---

            // Creating objects (instances) with different data
            Student s1 = new Student("Ahmad", 20, 85.5);
            Student s2 = new Student("Lina", 21, 42.0);
            Student s3 = new Student("Omar", 22, 70.0);

            s2.UpdateGrade(55.0); // Modifying state via method

            Console.WriteLine("--- Student Records ---");
            s1.DisplayInfo();
            Console.WriteLine($"Result: {(s1.IsPassed() ? "Passed" : "Failed")}");

            s2.DisplayInfo();
            Console.WriteLine($"Result: {(s2.IsPassed() ? "Passed" : "Failed")}");

            s3.DisplayInfo();
            Console.WriteLine($"Result: {(s3.IsPassed() ? "Passed" : "Failed")}");

            // Accessing static member via Class name, not object name
            Console.WriteLine($"\nTotal Students Created: {Student.studentCount}");


            // --- Part 2: Methods & Logic Exercises ---

            Console.WriteLine("\n--- Logic Exercises Results ---");

            // 1. Even or Odd Logic
            int checkNum = 7;
            string res = (checkNum % 2 == 0) ? "even" : "odd";
            Console.WriteLine($"Q1: The number {checkNum} is {res}.");

            // 2. Finding 2nd Smallest using Sorting
            int[] nums = { 4, -3, 7, 2, 0 };
            Array.Sort(nums); // Sorting ascending: -3, 0, 2, 4, 7
            Console.WriteLine($"Q2: 2nd Smallest is {nums[1]}");

            // 3. Factorial using Loop
            int fInput = 5;
            int factorial = 1;
            for (int i = 1; i <= fInput; i++) factorial *= i;
            Console.WriteLine($"Q3: Factorial of {fInput} is {factorial}");

            // 5. Largest in Array using foreach
            int[] arr = { 3, 1, 4, 1, 5, 9 };
            int max = arr[0];
            foreach (int val in arr) if (val > max) max = val;
            Console.WriteLine($"Q5: Largest number is {max}");

            // 6. Nested Loop for Number Pattern
            Console.WriteLine("Q6: Pattern Output:");
            int pRows = 5, currentNum = 1;
            for (int i = 1; i <= pRows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(currentNum + " ");
                    currentNum++;
                }
                Console.WriteLine();
            }

            // 7. Pyramid Star Pattern (Optional)
            Console.WriteLine("Q7: Pyramid:");
            int h = 4;
            for (int i = 1; i <= h; i++)
            {
                // Print leading spaces for alignment
                for (int j = 1; j <= h - i; j++) Console.Write(" ");
                // Print stars (2*i - 1) for odd-numbered progression
                for (int k = 1; k <= (2 * i - 1); k++) Console.Write("*");
                Console.WriteLine();
            }

            // 8. Separate Sums for Even/Odd (Optional)
            int[] data = { 1, 2, 3, 4, 5, 6 };
            int eSum = 0, oSum = 0;
            foreach (int x in data)
            {
                if (x % 2 == 0) eSum += x; else oSum += x;
            }
            Console.WriteLine($"Q8: Even Sum: {eSum}, Odd Sum: {oSum}");

            // 9. Common Elements using Nested Loops (Optional)
            int[] a1 = { 1, 2, 3, 4 };
            int[] a2 = { 3, 4, 5, 6 };
            Console.Write("Q9: Common elements: ");
            foreach (int x in a1)
            {
                foreach (int y in a2)
                {
                    if (x == y) Console.Write(x + " ");
                }
            }

            Console.WriteLine("\n\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
using System;
using System.Collections.Generic;

namespace depi2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> studentGrades = new List<int>();

            int grades;
            Console.Write("how many students grades you want to enter ?   ");
            string input = Console.ReadLine();
            bool IsValid = int.TryParse(input, out grades);

            if (IsValid && grades > 0)
            {
                for (int i = 0; i < grades; i++)
                {
                    Console.Write("enter the student grade please : ");
                    string student_grade = Console.ReadLine();
                    bool isGradeValid = int.TryParse(student_grade, out int grade);

                    if (isGradeValid && grade >= 0 && grade <= 100)
                    {
                        studentGrades.Add(grade);
                    }
                    else
                    {
                        Console.WriteLine("Invalid grade! Must be a number between 0 and 100. Skipping.");
                    }
                }

                int normalTotal = CalculateTotal(studentGrades);
                int bonusTotal = CalculateTotal(studentGrades, 5);

                Console.WriteLine($"Normal total: {normalTotal}");
                Console.WriteLine($"Total with bonus (5 points): {bonusTotal}");
            }
            else
            {
                Console.WriteLine("Invalid input! Please enter a valid number of students.");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static int CalculateTotal(List<int> grades)
        {
            int sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            return sum;
        }

        static int CalculateTotal(List<int> grades, int bonus)
        {
            int sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            return sum + bonus;
        }
    }
}
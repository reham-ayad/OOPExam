using System;

namespace EXAM
{
    internal class MCQ : Qustion
    {
        public static string[,] choices;
        public MCQ() { }

        public MCQ(int numberOfQuestions)
        {
            choices = new string[numberOfQuestions, 3];
        }

        public void enterchoices(int questionIndex)
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Please enter choice {i + 1} for Question {questionIndex + 1}:");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine(" Invalid input. Please enter a non-empty choice.");
                    i--;
                }
                else
                {
                    choices[questionIndex, i] = input;
                }
            }
        }

        public void getchoices(int questionIndex)
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"{i + 1}- {choices[questionIndex, i]}");
            }
        }
    }
}

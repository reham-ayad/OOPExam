using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace EXAM
{
    public class StartExam
    {

        public  int subject;
        Answers answers = new Answers();
        public void startingorNot()
        {
            Console.WriteLine("Do you need to start the exam? (Y/N)");
            string answer = Console.ReadLine();

            if (answer?.ToUpper() == "Y")
            {
                Console.Clear();
                startTheExam();
            }
            else if (answer?.ToUpper() == "N")
            {
                {
                    Console.WriteLine("Exam cancelled.");
                }
            }
            else
            {
                startingorNot();
            }
        }

        public void startTheExam()
        {

            
            int total = 0;
            List<int> userAnswer = new List<int>();

            Stopwatch timer = new Stopwatch();
            timer.Start();

            for (int i = 0; i < ExamDescribe.NumberofQuestions; i++)
            {
                Console.WriteLine($"\nQuestion {i + 1} ({ExamDescribe.QuestionType[i]})");
                Console.WriteLine(ExamDescribe.QuestionTexts[i]);
                Console.WriteLine($"Mark: {ExamDescribe.QuestionMarks[i]}");

                if (ExamDescribe.QuestionType[i] == "MCQ")
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.WriteLine($"{j + 1}. {MCQ.choices[i, j]}");
                    }
                }
                else if (ExamDescribe.QuestionType[i] == "TRUE/FALSE")
                {
                    Console.WriteLine("1. True");
                    Console.WriteLine("2. False");
                }

                Console.Write("Enter your answer (number): ");
                int ans;
                while (!int.TryParse(Console.ReadLine(), out ans))
                {
                    Console.WriteLine("Invalid input, please enter a number.");
                }
                userAnswer.Add(ans);
            }

            timer.Stop();
            TimeSpan examDuration = timer.Elapsed;

            for (int i = 0; i < ExamDescribe.NumberofQuestions; i++)
            {
                if (ExamDescribe.answers.AnswerList[i] == userAnswer[i])
                {
                    total += ExamDescribe.QuestionMarks[i];
                }
            }
            Console.Clear();
            showReport(userAnswer, total, examDuration);
        }

        private void showReport(List<int> userAnswer, int total, TimeSpan duration)
        {
            Console.WriteLine("\n   YOUR RESULT \n");

            for (int i = 0; i < ExamDescribe.NumberofQuestions; i++)
            {
                string correctAnswerText = "";
                string studentAnswerText = "";

                if (ExamDescribe.QuestionType[i] == "MCQ")
                {
                    correctAnswerText = MCQ.choices[i, ExamDescribe.answers.AnswerList[i] - 1];
                    studentAnswerText = MCQ.choices[i, userAnswer[i] - 1];
                }
                else if (ExamDescribe.QuestionType[i] == "TRUE/FALSE")
                {
                    correctAnswerText = ExamDescribe.answers.AnswerList[i] == 1 ? "True" : "False";
                    studentAnswerText = userAnswer[i] == 1 ? "True" : "False";
                }

                if (subject == 2) // Final exam
                {
                    Console.WriteLine($"Q{i + 1}: {ExamDescribe.QuestionTexts[i]}");
                    Console.WriteLine($"   Your Answer:    {studentAnswerText}");
                    Console.WriteLine($"   Correct Answer: {correctAnswerText}");
                    Console.WriteLine($"   Mark: {(studentAnswerText == correctAnswerText ? ExamDescribe.QuestionMarks[i] : 0)} / {ExamDescribe.QuestionMarks[i]}");
                    Console.WriteLine("");
                }
                else if (subject == 1) // Practical exam
                {
                    Console.WriteLine($"Q{i + 1}: {ExamDescribe.QuestionTexts[i]}");
                    Console.WriteLine($"   Correct Answer: {correctAnswerText}");
                    Console.WriteLine("");
                }
            }

            Console.WriteLine($"\nTime Taken: {duration.Minutes} min {duration.Seconds} sec");
            Console.WriteLine($" Total Mark: {total} / {ExamDescribe.QuestionMarks.Sum()}");
            Console.WriteLine("\n");
        }

    }
}

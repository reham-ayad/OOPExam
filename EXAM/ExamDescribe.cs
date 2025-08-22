using System;

namespace EXAM
{
    internal class ExamDescribe : MCQ
    {
        trueorfalseQustion trueorfalse = new trueorfalseQustion();

        protected int time;
        public static int NumberofQuestions;
        protected static int typeofqustion;

        public static Answers answers = new Answers();

        public static string[]? QuestionTexts;
        public static int[]? QuestionMarks;
        public static string[]? QuestionType;


        public void settime()
        {
            Console.WriteLine("Please enter the time for exam (30 to 180 minutes):");
            int.TryParse(Console.ReadLine(), out time);
            if (time < 30 || time > 180)
            {
                Console.WriteLine(" Invalid time. Must be between 30 and 180.");
                settime();
            }
        }

        public void getNumberofQuestions()
        {
            Console.WriteLine("Please enter the number of the questions:");
            int.TryParse(Console.ReadLine(), out NumberofQuestions);
            if (NumberofQuestions == 0 || NumberofQuestions == null)
            {
                getNumberofQuestions();
            }
            else
            {
                QuestionTexts = new string[NumberofQuestions];
                QuestionMarks = new int[NumberofQuestions];
                QuestionType = new string[NumberofQuestions];
                answers.AnswerList = new int[NumberofQuestions];

                choices = new string[NumberofQuestions, 3];
            }
        }

        public void getallqustionsfinal()
        {
            for (int i = 0; i < NumberofQuestions; i++)
            {
                Console.WriteLine($"Enter the type of question {i + 1} (1 → MCQ | 2 → TRUE/FALSE):");
                int.TryParse(Console.ReadLine(), out typeofqustion);

                if (typeofqustion == 1) 
                {

                    QuestionTexts[i] = getHeaderofthequestion(i + 1);
                    QuestionMarks[i] = getmark(i);
                    enterchoices(i);
                    getrightanswer();
                    QuestionType[i] = "MCQ";
                    answers.AnswerList[i] = rightanswer;
                }
                else if (typeofqustion == 2)
                {
                    QuestionTexts[i] = trueorfalse.getHeaderofthequestion(i + 1);
                    QuestionMarks[i] = trueorfalse.getmark(i);
                    trueorfalse.getrightanswer();
                    answers.AnswerList[i] = trueorfalse.rightanswer;
                    QuestionType[i] = "TRUE/FALSE";
                }
                else
                {
                    Console.WriteLine(" Invalid type. Please enter (1 → MCQ | 2 → TRUE/FALSE).");
                    i--;
                }
            }
        }

        public void getallqustionspractical()
        {
            for (int i = 0; i < NumberofQuestions; i++)
            {
                QuestionTexts[i] = trueorfalse.getHeaderofthequestion(i + 1);
                QuestionMarks[i] = trueorfalse.getmark(i);
                trueorfalse.getrightanswer();
                answers.AnswerList[i] = trueorfalse.rightanswer;
                QuestionType[i] = "TRUE/FALSE";
            }
        }
    }
}

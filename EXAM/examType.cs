using System;

namespace EXAM
{
    internal class examType
    {

        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string Examofthesubject { get; set; }


        ExamDescribe exam = new ExamDescribe();
        StartExam startExam = new StartExam();

        protected static int type;

        public string typeOfExam()
        {
            return "Please Enter the type of the exam (1 for practical | 2 for final)";
        }

        public void ReadExamType()
        {
            Console.WriteLine(typeOfExam());
            bool answer = int.TryParse(Console.ReadLine(), out type);
            if (answer == false)
            {
                Console.WriteLine("invalid Type please enter ( 1 for practical | 2 for final) ");
            }
            else
            {
                if (type == 1)
                {

                    exam.getNumberofQuestions();
                    exam.settime();
                    exam.getallqustionspractical();
                    startExam.subject = type;
                    startExam.startingorNot();

                }
                else if (type == 2)
                {
                    exam.getNumberofQuestions();
                    exam.settime();
                    exam.getallqustionsfinal();
                    startExam.subject = type;
                    startExam.startingorNot();


                }
                else
                {
                    Console.WriteLine("Enter valid type of qustion!!!!  (1 for practical | 2 for final)");
                    ReadExamType();
                }
            }

        }
    }
}

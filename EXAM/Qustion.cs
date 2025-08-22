using System;

namespace EXAM
{
    internal class Qustion
    {
        protected string? Headerofthequestion;
        protected int mark;
        public int rightanswer;

        public string getHeaderofthequestion(int x)
        {
            Console.WriteLine($"please enter Header of the question {x}");
            Headerofthequestion = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(Headerofthequestion))
            {
                Console.WriteLine("Please enter a valid question.");
                return getHeaderofthequestion(x);
            }
            return Headerofthequestion;
        }

        public int getmark(int x)
        {
            Console.WriteLine("Please enter question mark:");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int mark))
            {
                return mark; 
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return getmark(x);  
            }
        }


        public virtual void getrightanswer()
        {
            Console.WriteLine("Please enter question right answer (number 1 to 3):");
            int.TryParse(Console.ReadLine(), out rightanswer);
            if (rightanswer > 3 || rightanswer == 0)
            {
                Console.WriteLine("Invalid answer, please enter number between (1:3)");
                getrightanswer();
            }
        }
    }
}

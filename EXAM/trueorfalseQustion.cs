using System;

namespace EXAM
{
    internal class trueorfalseQustion : Qustion
    {
        override public void getrightanswer()
        {
            Console.WriteLine("please enter question right answer (true : 1 | false : 2 )");
            int.TryParse(Console.ReadLine(), out rightanswer);

            if (rightanswer != 2 && rightanswer != 1)
            {
                Console.WriteLine("invalid answer please enter number between (1:2)");
                getrightanswer();
            }
        }
    }
}

namespace EXAM
{
    internal class Answers
    {
        public int[]? AnswerList;
      public  int AnswerId;
    public    string? AnswerText;
        public void getrightanswer(int index)
        {
            if (AnswerList != null)
            {
                AnswerList[index] = rightanswer;
            }
        }

        public int rightanswer { get; set; }
    }
}

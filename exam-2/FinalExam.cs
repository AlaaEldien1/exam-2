using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class FinalExam : Exam 
    {
        public FinalExam(DateTime examdate , TimeSpan examduration  ) 
            : base ( examdate ,  examduration   )
        { }
        public override void ShowExam()
        {
            Console.WriteLine($"the final Exam date {ExamDate} Duration {ExamDuration}");
            foreach(var q in Questions)
            {
                q.DisplayQuestion();
                Console.WriteLine($"the correct answer is {q.RightAnswer.AnswerText}");
            }
        }
    }
}

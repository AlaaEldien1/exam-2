using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class PracticalExam : Exam 
    {
        public PracticalExam(DateTime examdate, TimeSpan examduration  ) 
            : base(examdate, examduration )
        {
        }
        public override void ShowExam()
        {
            Console.WriteLine($"the Practical Exam Date {ExamDate}, Duration {ExamDuration}");
            foreach(var q in Questions)
            {
                q.DisplayQuestion();
                Console.WriteLine($"the right answer is {q.RightAnswer.AnswerText}");
            }
        }

    }
}

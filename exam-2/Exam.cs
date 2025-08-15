using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class Exam
    {
        public DateTime ExamDate { get; set; }
        public TimeSpan ExamDuration { get; set; }
        public List <Question> Questions { get; set; } = new List <Question> ();
        public int NumberOfQuestions => Questions.Count;
        public Exam(DateTime examdate , TimeSpan examduration  ) {
            ExamDate = examdate;
            ExamDuration = examduration;
        }
        public virtual void ShowExam () {
            Console.WriteLine("the Exam ...");
        }
        public void AddQuestion(Question question) { 
            Questions .Add(question);
        }
    }
}

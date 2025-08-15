using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class MCQ : Question
    {
        public MCQ (string header , string body , int mark, Answer[] options , int correctAnswerId)
        : base (header , body , mark)
        { 
            AnswerList = options ;
            for (int i = 0;  i < AnswerList.Length; i++) {
                if (AnswerList[i].AnswerId == correctAnswerId)
                {
                    RightAnswer = AnswerList[i];
                    break;
                }
            }
        }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}\n {Body}");

            foreach (Answer answer in AnswerList) {
                Console.WriteLine($"{answer.AnswerId} . {answer.AnswerText}");
            }
        }
    }
}

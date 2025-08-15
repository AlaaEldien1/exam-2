using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class TrueOrFalse : Question
    {
      public TrueOrFalse(string header , string body ,int mark , bool correctAnswer)
        : base(header, body, mark)
        {

            AnswerList = new Answer[] { new Answer(1, "true"), new Answer(2, "false") };
            RightAnswer = correctAnswer ? AnswerList[0] : AnswerList[1];
            
        }
        public bool CorrectAnswerBool ()
        {
           
            
                return RightAnswer.AnswerText.ToLower() == "true";
            
        }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"{Header}\n {Body}");
            Console.WriteLine($" 1. {AnswerList[0].AnswerId} {AnswerList[0].AnswerText}");
            Console.WriteLine($" 2. {AnswerList[1].AnswerId} {AnswerList[1].AnswerText}");

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }
        public Question (string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }
        public override string ToString()
        {
         return $"{Header} \n {Body}  \n {Mark}";
        }
        public virtual void DisplayQuestion()
        {
            Console.WriteLine($"{Header}\n {Body}");
        }

    }
}

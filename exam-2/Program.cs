using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter exam type (1 for Final, 2 for Practical): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter exam date (yyyy-mm-dd): ");
            DateTime examDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter exam duration in minutes: ");
            int durationMinutes = int.Parse(Console.ReadLine());

            Exam exam;
            if (examType == 1)
                exam = new FinalExam(examDate, TimeSpan.FromMinutes(durationMinutes));
            else if (examType == 2)
                exam = new PracticalExam(examDate, TimeSpan.FromMinutes(durationMinutes));
            else
            {
                Console.WriteLine("Invalid exam type. Defaulting to Final Exam.");
                exam = new FinalExam(examDate, TimeSpan.FromMinutes(durationMinutes));
            }

            Console.Write("How many questions to add? ");
            int questionCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < questionCount; i++)
            {
                Console.WriteLine($"\nQuestion #{i + 1}");

                int qType;
                if (examType == 1)
                {
                    Console.Write("Enter question type (1 for MCQ, 2 for True/False): ");
                    qType = int.Parse(Console.ReadLine());
                }
                else
                {
                    Console.WriteLine("Practical exam only accepts MCQ questions.");
                    qType = 1;
                }

                Console.Write("Enter question header: ");
                string header = Console.ReadLine();

                Console.Write("Enter question body: ");
                string body = Console.ReadLine();

                Console.Write("Enter question mark: ");
                int mark = int.Parse(Console.ReadLine());

                if (qType == 1)
                {
                    Console.Write("How many options? ");
                    int optionsCount = int.Parse(Console.ReadLine());

                    Answer[] options = new Answer[optionsCount];
                    for (int j = 0; j < optionsCount; j++)
                    {
                        Console.Write($"Enter option {j + 1} text: ");
                        string optText = Console.ReadLine();
                        options[j] = new Answer(j + 1, optText);
                    }

                    Console.Write("Enter correct answer id: ");
                    int correctId = int.Parse(Console.ReadLine());

                    MCQ mcq = new MCQ(header, body, mark, options, correctId);
                    exam.AddQuestion(mcq);
                }
                else if (qType == 2)
                {
                    Console.Write("Enter correct answer (true/false): ");
                    bool correctAnswer = bool.Parse(Console.ReadLine());

                    TrueOrFalse tf = new TrueOrFalse(header, body, mark, correctAnswer);
                    exam.AddQuestion(tf);
                }
                else
                {
                    Console.WriteLine("Invalid question type.");
                    i--;
                }
            }

            Subject subject = new Subject(1, "Sample Subject", exam);

            Console.Write("\nDo you want to take the exam? (1 for Yes, 2 for No): ");
            int takeExamChoice = int.Parse(Console.ReadLine());

            if (takeExamChoice == 1)
            {
                int totalScore = 0;
                int userScore = 0;

                List<(Question question, string userAnswer)> userResponses = new List<(Question, string)>();

                Console.WriteLine("\n===== Exam Started =====");

                foreach (var q in exam.Questions)
                {
                    Console.WriteLine($"\n{q.Header}: {q.Body}");
                    totalScore += q.Mark;

                    string userAnswer = "";

                    if (q is MCQ mcq)
                    {
                        foreach (var ans in mcq.AnswerList)
                            Console.WriteLine($"{ans.AnswerId}. {ans.AnswerText}");

                        Console.Write("Your answer (enter option number): ");
                        int userAnsId = int.Parse(Console.ReadLine());
                        userAnswer = userAnsId.ToString();

                        if (userAnsId == mcq.RightAnswer.AnswerId)
                        {
                            userScore += mcq.Mark;
                        }
                    }
                    else if (q is TrueOrFalse tf)
                    {
                        Console.Write("Your answer (true/false): ");
                        string input = Console.ReadLine().Trim().ToLower();
                        userAnswer = input;

                        bool userAns = (input == "true" || input == "t" || input == "1");
                        if (userAns == tf.CorrectAnswerBool())
                        {
                            userScore += tf.Mark;
                        }
                    }

                    userResponses.Add((q, userAnswer));
                }

                Console.WriteLine("\n===== Exam Finished =====");

                if (exam is FinalExam)
                {
                    Console.WriteLine($"Your Grade: {userScore}/{totalScore}");
                    Console.WriteLine("Review of Questions, Your Answers, and Correct Answers:");

                    foreach (var (q, ans) in userResponses)
                    {
                        Console.WriteLine($"\n{q.Header}: {q.Body}");
                        Console.WriteLine($"Your Answer: {ans}");

                        if (q is MCQ mcq)
                        {
                            Console.WriteLine($"Correct Answer: {mcq.RightAnswer.AnswerText}");
                        }
                        else if (q is TrueOrFalse tf)
                        {
                            Console.WriteLine($"Correct Answer: {tf.CorrectAnswerBool()}");
                        }
                    }
                }
                else if (exam is PracticalExam)
                {
                    Console.WriteLine("Correct Answers:");

                    foreach (var (q, _) in userResponses)
                    {
                        Console.WriteLine($"\n{q.Header}: {q.Body}");

                        if (q is MCQ mcq)
                        {
                            Console.WriteLine($"Correct Answer: {mcq.RightAnswer.AnswerText}");
                        }
                        else if (q is TrueOrFalse tf)
                        {
                            Console.WriteLine($"Correct Answer : {tf.CorrectAnswerBool()}");
                        }
                    }
                }
            }


        }

    }
}

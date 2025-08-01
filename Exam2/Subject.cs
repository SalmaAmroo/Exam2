using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public Subject(int SubjectId, string SubjectName)
        {
            this.SubjectId = SubjectId;
            this.SubjectName = SubjectName;
        }

        public void MakeExam()
        {
            Console.Write("Enter  (1 = FinalExam OR 2 = PracticalExam): ");
            int Type = int.Parse(Console.ReadLine());

            Console.Write("Enter mint of exam : ");
            int Time = int.Parse(Console.ReadLine());

            Console.Write("Enter number of questions: ");
            int Number = int.Parse(Console.ReadLine());

            Exam = Type == 1? new FinalExam(Time, Number) : new PracticalExam(Time, Number);
            
            Exam.Questions = new Questions[Number];

            for (int i = 0; i < Number; i++)
            {
                Console.WriteLine($"\n Creating Question {i + 1}");

                int QuestionType;

                if (Exam is PracticalExam)
                {
                    Console.WriteLine("This is a Practical Exam → Only MCQ questions are allowed.");
                    QuestionType = 1;  
                }
                else
                {
                    Console.Write("Enter 1:MCQ, 2:True/False: ");
                    QuestionType = int.Parse(Console.ReadLine());
                }

                Console.Write("Enter header: ");
                string header = Console.ReadLine();

                Console.Write("Enter body: ");
                string body = Console.ReadLine();

                Console.Write("Enter mark: ");
                int mark = int.Parse(Console.ReadLine());

                Questions q = QuestionType == 1? new MCQQuestions(header, body, mark): new TrueFalseQuestions(header, body, mark);

                int AnswerCount = QuestionType == 1 ? 3 : 2;
                Answers[] answers = new Answers[AnswerCount];

                for (int j = 0; j < AnswerCount; j++)
                {
                    Console.Write($"Enter answer {j + 1}: ");
                    answers[j] = new Answers(j + 1, Console.ReadLine());
                }

                q.Answers = answers;

                Console.Write("Enter correct answer ID: ");
                int correct = int.Parse(Console.ReadLine());
                foreach (Answers ans in answers)
                {
                    if (ans.AnswerId == correct)
                    {
                        q.RightAnswer = ans;
                        break;
                    }
                }

                Exam.Questions[i] = q;
            }
        }
    }
}

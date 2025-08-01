using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    public abstract class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }

        public Questions[] Questions { get; set; }


        public Exam (int TimeOfExam, int NumberOfQuestions)
        {
            this.TimeOfExam = TimeOfExam;
            this.NumberOfQuestions = NumberOfQuestions;
        }

        public abstract void ShowExam();
    }


    public class FinalExam : Exam
    {
        public FinalExam(int TimeOfExam, int NumberOfQuestions) : base(TimeOfExam, NumberOfQuestions)
        { }
        public override void ShowExam()
        {
            int TotalMarks = 0;
            Console.WriteLine(" << :D  Final Exam  :D >>");

            for (int i = 0; i < Questions.Length; i++)
            {
                Questions q = Questions[i];

                Console.WriteLine($"\nQuestion {i + 1}: {q.Header}");
                Console.WriteLine(q.Body);

                foreach (Answers ans in q.Answers)
                {
                    Console.WriteLine(ans);
                }

                Console.Write("Enter your answer ID: ");
                int answerId = int.Parse(Console.ReadLine());

                if (answerId == q.RightAnswer.AnswerId)
                {
                    TotalMarks += q.Marks;
                }


                Console.WriteLine($"\nYour Grade: {TotalMarks}");
            }
        }

    }

    public class  PracticalExam : Exam
    {
        public PracticalExam(int TimeOfExam, int NumberOfQuestions) : base(TimeOfExam, NumberOfQuestions)
        { }
        public override void ShowExam()
        {
            Console.WriteLine(" <<3 Practical Exam <<---");
            for (int i = 0; i < Questions.Length; i++)
            {
                Questions q = Questions[i];  

                Console.WriteLine($"\nQ{i + 1}: {q.Header}\n{q.Body}");

                foreach (Answers ans in q.Answers)  
                {
                    Console.WriteLine(ans);
                }

                Console.Write("Enter your answer ID: ");
                int userAnswer = int.Parse(Console.ReadLine());

                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerId} - {q.RightAnswer.AnswerText}");
            }
        }

    }

}

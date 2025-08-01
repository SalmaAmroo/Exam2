using System.Diagnostics;

namespace Exam2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject Sub1 = new Subject(10, "C#");
            Sub1.MakeExam();
            Console.Clear();

            Console.Write("Do You Want To Start The Exam (y | n): ");
            if (char.Parse(Console.ReadLine()) == 'y')
            {
                Stopwatch SW = new Stopwatch();
                SW.Start();
                Sub1.Exam.ShowExam();
                Console.WriteLine($"\nThe Elapsed Time = {SW.Elapsed}");
            }
        }
    }
}

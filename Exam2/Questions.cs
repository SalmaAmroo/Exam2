using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    public abstract class Questions : ICloneable, IComparable<Questions>
    {
        public string? Header { get; set; }
        public string? Body { get; set; }

        public int Marks { get; set; }

        public Answers[]? Answers { get; set; }

        public Answers RightAnswer { get; set; }

        public Questions(string? Header, string? Body, int Marks)
        {
            this.Header = Header;
            this.Body = Body;
            this.Marks = Marks;
        }

        public abstract object Clone();

        public int CompareTo(Questions? Q)
        {
            return this.Marks.CompareTo(Q?.Marks ?? 0);
        }
       
    }


    public class MCQQuestions : Questions
    {
        public MCQQuestions(string? Header, string? Body, int Marks) : base(Header, Body, Marks)
        { }

        public override object Clone()
        {
            return new MCQQuestions(Header, Body, Marks)
            {
                Answers = (Answers[]?)this.Answers?.Clone(),
                RightAnswer = this.RightAnswer
            };
        }


    }

    public class TrueFalseQuestions : Questions
    {
        public TrueFalseQuestions(string? Header, string? Body, int Marks) : base(Header, Body, Marks)
        { }
        public override object Clone()
        {
            return new TrueFalseQuestions(Header, Body, Marks)
            {
                Answers = (Answers[]?)this.Answers?.Clone(),
                RightAnswer = this.RightAnswer
            };
        }
    }
}

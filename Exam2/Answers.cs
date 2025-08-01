using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    public class Answers
    {
        public int AnswerId { set; get; }
        public string AnswerText { set; get; }

        public Answers(int AnswerId, string AnswerText)
        {
           this.AnswerId = AnswerId;
           this.AnswerText = AnswerText;
        }
    }
}

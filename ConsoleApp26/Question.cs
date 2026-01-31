using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp26
{
    internal class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public char  Correct { get; set; }

        public Question(string text, string[] options,char correct)
        {
            Text = text;
            Options = options;
            Correct = correct;               
        }


    }
}

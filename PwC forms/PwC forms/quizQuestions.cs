using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PwC_forms
{
    public class multichoiceQuestions
    {
        public int QuestionID {  get; set; } // Properties with getters and setters to allow creation of a question object
        public string Question {  get; set; }
        public string correctAnswer { get; set; }
        public string wrongAnswer1 { get; set; }
        public string wrongAnswer2 { get; set; }
        public string wrongAnswer3 {  get; set; }

    }
    public class DragDropQuestion // Seperate class for drag & drop questions as they operate differently
    {
        public int QuestionID { get; set; }
        public string Question { get; set; }
        public string Answer1 { get; set; }
        public string Answer2 { get; set; }
        public string Answer3 { get; set; }
        public string Elab1 {  get; set; }
        public string Elab2 { get; set; }
        public string Elab3 { get; set; }
    }
}

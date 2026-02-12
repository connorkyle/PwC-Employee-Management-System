using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PwC_forms
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (File.Exists(AppDomain.CurrentDomain.BaseDirectory + "employees.txt") && File.Exists(AppDomain.CurrentDomain.BaseDirectory + "questions.txt"))
            {
                using (StreamReader sReader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + "employees.txt"))
                {
                    while (!sReader.EndOfStream) // Read until the end of the text file
                    {
                        Employee temp = new Employee();
                        temp.EmployeeID = Convert.ToInt32(sReader.ReadLine());
                        temp.username = sReader.ReadLine();
                        temp.forename = sReader.ReadLine();
                        temp.surname = sReader.ReadLine();
                        temp.address = sReader.ReadLine();
                        temp.telNo = sReader.ReadLine();
                        temp.YrsExperience = sReader.ReadLine();
                        temp.education = sReader.ReadLine();
                        temp.quizScore = Convert.ToInt32(sReader.ReadLine());
                        temp.salary = Convert.ToDouble(sReader.ReadLine());
                        temp.medical = sReader.ReadLine();
                        Global.EmployeeList.Add(temp); // Adds employees details from the text file into a list in the program
                    }
                }
                using (StreamReader sReader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + "questions.txt"))
                {
                    while (!sReader.EndOfStream) // Read until the end of the text file
                    {
                        multichoiceQuestions temp = new multichoiceQuestions();
                        temp.QuestionID = Convert.ToInt32(sReader.ReadLine());
                        temp.Question = sReader.ReadLine();
                        temp.wrongAnswer1 = sReader.ReadLine();
                        temp.wrongAnswer2 = sReader.ReadLine();
                        temp.wrongAnswer3 = sReader.ReadLine();
                        temp.correctAnswer = sReader.ReadLine();
                        Global.multichoiceQsList.Add(temp); // Adds questions and their details into a list in the program
                    }
                }
                using (StreamReader sReader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + "dragdropQuestions.txt"))
                {
                    while (!sReader.EndOfStream) // Read until the end of the textfile
                    {
                        DragDropQuestion temp = new DragDropQuestion();
                        temp.QuestionID = Convert.ToInt32(sReader.ReadLine());
                        temp.Question = sReader.ReadLine();
                        temp.Answer1 = sReader.ReadLine();
                        temp.Answer2 = sReader.ReadLine();
                        temp.Answer3 = sReader.ReadLine();
                        temp.Elab1 = sReader.ReadLine();
                        temp.Elab2 = sReader.ReadLine();
                        temp.Elab3 = sReader.ReadLine();
                        Global.DragDropList.Add(temp);
                    }
                }
                Application.Run(new frmLogin()); // Run the application
            }
        }
    }
}

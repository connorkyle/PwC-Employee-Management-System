using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms.Design;
using System.Threading;

namespace PwC_forms
{
    public static class Global
    {
        public static List<Employee> EmployeeList = new List<Employee>(); // Empty list of employees - this is filled from the text file
        public static List<multichoiceQuestions> multichoiceQsList = new List<multichoiceQuestions>(); // Empty list of quiz questions - this is filled from the text file
        public static List<DragDropQuestion> DragDropList = new List<DragDropQuestion>(); // Empty list of drag & drop quiz questions - this is filled from the text file
        public static int currentQuestionNo; // Variable to keep track of the question number in the quiz
        public static int currentplayerScore; // Variable to keep track of the player score in the quiz
        public static int currentplayerID; // Variables to keep track of which employee is taking the quiz:
        public static string currentplayerUsername = null;
        public static List<multichoiceQuestions> shuffledQuestions; // List to hold shuffled questions
        public static List<DragDropQuestion> shuffledDragDrops; // List to hold shuffled drag & drop questions
        public static bool QuizCompleted = false; // Flag to show when the quiz is completed
        public static bool DarkMode = false; // Non-implemented flag for dark mode in the system
        public static string previousForm; // Used to navigate back to the previous form from the help form
        public static void shuffleQs()
        {
            // Shuffle the list of questions
            shuffledQuestions = Global.multichoiceQsList.OrderBy(q => Guid.NewGuid()).ToList();
        }
        public static void shuffleDragDrops()
        {
            // Shuffle the second list of questions
            shuffledDragDrops = Global.DragDropList.OrderBy(q => Guid.NewGuid()).ToList();
        }

        
        public static void saveDetails() // Method carried out across several forms
        {
            using (StreamWriter sWriter = new
            StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "employees.txt", false)) // Adds new employees to a text file
            {
                for (int i = 0; i < EmployeeList.Count; i++)// as long as i is lesser than the employee list, add 1 to the ID as thy are created.
                {
                    sWriter.WriteLine(EmployeeList[i].EmployeeID); // Writing employee details to a text file (employees.txt)
                    sWriter.WriteLine(EmployeeList[i].username);
                    sWriter.WriteLine(EmployeeList[i].forename);
                    sWriter.WriteLine(EmployeeList[i].surname);
                    sWriter.WriteLine(EmployeeList[i].address);
                    sWriter.WriteLine(EmployeeList[i].telNo);
                    sWriter.WriteLine(EmployeeList[i].YrsExperience);
                    sWriter.WriteLine(EmployeeList[i].education);
                    sWriter.WriteLine(EmployeeList[i].quizScore);
                    sWriter.WriteLine(EmployeeList[i].salary);
                    sWriter.WriteLine(EmployeeList[i].medical);
                }
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PwC_forms
{
    public static class Global
    {
        public static List<Employee> EmployeeList = new List<Employee>();
        public static List<multichoiceQuestions> multichoiceQuestions = new List<multichoiceQuestions>();
        public static int currentplayerScore;
        public static string currentplayerUsername;

        public static void currentplayer()
        {
        }
        public static int? currentEmployeeID = null;
        public static void saveDetails()
        {
            using (StreamWriter sWriter = new
            StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "employees.txt", false)) //adds new employees to a text file
            {
                for (int i = 0; i < EmployeeList.Count; i++)// as long as i is lesser than the employee list, add 1 to the ID as thy are created.
                {
                    sWriter.WriteLine(EmployeeList[i].EmployeeID);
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
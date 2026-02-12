using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PwC_forms
{
    public class Employee
    {
        public int EmployeeID { get; set; } // Properties with getters and setters to allow creation of a question object
        public string forename { get; set; }
        public string surname { get; set; }
        public string username { get; set; }
        public string address { get; set; }
        public string telNo { get; set; }
        public string YrsExperience { get; set; }
        public string education { get; set; }
        public int quizScore { get; set; }
        public double salary { get; set; }
        public string medical{ get; set; }

        public double calculateSalary() // Internal method to return the salary of an employee after their details are changed,
                                        // via the edit employees forms or in the quiz. Having an internal method makes the code
                                        // simpler to understand as it avoids repetition of the same instructions across multiple forms
        {
            int yearsExperience = Convert.ToInt32(YrsExperience);
            double baseSalary = 20000; // Base salary to be multiplied
            double newsalary; // Variable to hold the new salary before it is assigned to temp.salary
            if (yearsExperience >= 10) // If the years of experience is greater than 10,
            {
                newsalary = baseSalary * 1.5; // then multiply the salary.
            }
            else if (yearsExperience > 5) // If greater than five, 
            {
                newsalary = baseSalary * 1.25; // The salary is multiplied by a lesser amount.
            }
            else
            {
                newsalary = baseSalary; // If less than 5, the salary is not multiplied
            }
            if(quizScore >= 15)
            {
                newsalary *= 1.5; // If the quiz score is at the maximum the salary is increased by 50%
            }
            else if (quizScore >= 10) // If the quiz score is greater than or equal to 10, the salary is increased by 25%.
            {
                newsalary = newsalary * 1.25;
            }
            else if (quizScore >= 5) // If greater than or equal to 5, score is increased by 5%.
            {
                newsalary = newsalary * 1.05;
            }

            // Education-based salary bonus
            if (education == "PHD") // If the user entered PHD,
            {
                newsalary = newsalary * 1.5; // salary is multiplied
            }
            else if (education == "Masters") // If the user entered Masters,
            {
                newsalary = newsalary * 1.25; // salary is multiplied by a lesser amount
            }

            return newsalary;
        }
    }
}

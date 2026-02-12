using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PwC_forms
{
    public partial class frmPaycheck : Form
    {
        public frmPaycheck()
        {
            InitializeComponent();
        }
        private int? selectedEmployeeID = null; // Holds the EmployeeID of the selected employee
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text; // Declaring variables to make it easier to understand in the loop
                Employee temp = Global.EmployeeList.FirstOrDefault(emp => emp.username == search);
                for (int i = 0; i < Global.EmployeeList.Count; i++) // Loop through employee list to look for employee
                {
                    if (search == Global.EmployeeList[i].username) // Search by username
                    {
                        temp = Global.EmployeeList[i]; // Populating the empty employee object
                        break; // Ensure the search is not unnecessarily continued
                    }
                }

                if (temp != null)
                {
                    // Clear the list box and display only the selected employee's details
                    lstPaySlip.Items.Clear();
                    lstPaySlip.Items.Add($"Name: {temp.forename} {temp.surname}"); // Displaying full name
                    lstPaySlip.Items.Add($"Username: {temp.username}"); // Displaying username
                    lstPaySlip.Items.Add($"Quiz Score: {temp.quizScore}"); // Displaying score achieved in the quiz
                    lstPaySlip.Items.Add($"Years of Experience: {temp.YrsExperience}"); // Displaying the employee's prior years of experience
                    lstPaySlip.Items.Add($"Education level: {temp.education}"); // Displaying the employee's education level
                    lstPaySlip.Items.Add($"Salary: £{temp.salary}"); // Displaying the total salary of the employee

                    // Store the selected EmployeeID
                    selectedEmployeeID = temp.EmployeeID;
                }
                else
                {
                    // If no employee was found, show a message
                    MessageBox.Show("No employee found with the given username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // In case of any other unexpected exception
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnMainMenu_Click(object sender, EventArgs e) // Button to the main menu
        {
            frmMainMenu frmMainMenu = new frmMainMenu(); // Create new object instance of target form
            this.Hide(); // Hide this form
            frmMainMenu.Show(); // Display newly instantiated form
        }

        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Drop down tool strip navigation buttons
        {
            frmEditEmployees frm = new frmEditEmployees();
            this.Hide();
            frm.Show();
        }

        private void tsbtnRemoveEmployees_Click(object sender, EventArgs e)
        {
            frmRemoveEmployees frm = new frmRemoveEmployees();
            this.Hide();
            frm.Show();
        }

        private void tsbtnReports_Click(object sender, EventArgs e)
        {
            frmReports frm = new frmReports();
            this.Hide();
            frm.Show();
        }

        private void tsbtnQuiz_Click(object sender, EventArgs e)
        {
            frmEmployeeQuiz frm = new frmEmployeeQuiz();
            this.Hide();
            frm.Show();
        }

        private void tsbtnMedicalForm_Click(object sender, EventArgs e)
        {
            frmMedicalForm frm = new frmMedicalForm();
            this.Hide();
            frm.Show();
        }

        private void tsbtnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu main = new frmMainMenu();
            this.Hide();
            main.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e) // Navigation to the help form
        {
            Global.previousForm = "Paycheck"; // Ensuring the user can navigate back to this form from the help page easily
            frmHelp help = new frmHelp();
            help.Show();
            this.Hide();
        }
    }
}


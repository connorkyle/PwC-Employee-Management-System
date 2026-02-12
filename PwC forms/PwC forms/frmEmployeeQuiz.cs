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
    public partial class frmEmployeeQuiz : Form
    {
        Employee temp = new Employee(); // Creates empty employee object
        public frmEmployeeQuiz()
        {
            InitializeComponent();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            bool employeeFound = false; // Flag for if an employee is found
            try
            {
                string search = txtSearch.Text;
                for (int i = 0; i < Global.EmployeeList.Count; i++) // Loop through employee list
                {
                    if (search == Global.EmployeeList[i].username) // If the name searched matches a name in the list
                    {
                        temp = Global.EmployeeList[i]; // Assign it to the empty employee object 'temp'
                        employeeFound = true; // Flag set to true to be used in following if statement
                        break; // Break out of the loop once the employee is found
                    }
                }

                if (employeeFound)
                {
                    lblName.Text = temp.forename + " " + temp.surname; // Shows the name of the employee whose username was entered
                    lblName.Visible = true; // Feedback to show the user is entered into the quiz
                    btnStart.Visible = true; // Allows the user to start the quiz
                    // Makes start button appear if employee is found.
                    // this will make sure a username is recorded for the quiz
                }
                else
                {
                    MessageBox.Show("No employee found with the given employee username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }   // Validation error if employee cannot be found in the list

            }
            catch (Exception ex) // Catch-all for generic errors.
            {
                MessageBox.Show("Please enter a valid employee username." + ex.ToString());
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e) // navigation back to main menu
        {
            this.Hide(); // Hide this form
            frmMainMenu MMenu = new frmMainMenu(); // Create new object of the intended form
            MMenu.Show(); // Show the newly instantiated form
        }

        private void btnStart_Click(object sender, EventArgs e) // When button pressed, start quiz
        {
            Global.currentplayerUsername = txtSearch.Text; // Uses the username of the employee entered as player username
            Global.currentplayerScore = 0; // Resets current player score to prevent it from carrying over
            Global.currentQuestionNo = 0; // Resets the question number in case the quiz is played twice in one instance of the program.
            Global.QuizCompleted = false; // Avoids error checks in case the quiz is entered twice in one instance of the program.
            Global.shuffleQs(); // Calling method to shuffle the list of questions
            Global.shuffleDragDrops(); // Calling method to shuffle a seperate list for the drag and drop questions

            frmQuizQ1 q1 = new frmQuizQ1(); // Navigating to the first question in the quiz
            this.Hide();
            q1.Show();
        }

        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Tool strip drop-down navigation
        {
            frmEditEmployees add = new frmEditEmployees();
            this.Hide();
            add.Show();
        }

        private void tsbtnRemoveEmployees_Click(object sender, EventArgs e)
        {
            frmRemoveEmployees rem = new frmRemoveEmployees();
            this.Hide();
            rem.Show();
        }

        private void tsbtnReports_Click(object sender, EventArgs e)
        {
            frmReports reports = new frmReports();
            this.Hide();
            reports.Show();
        }

        private void tsbtnMedicalForm_Click(object sender, EventArgs e)
        {
            frmMedicalForm med = new frmMedicalForm();
            this.Hide();
            med.Show();
        }

        private void tsbtnPaycheck_Click(object sender, EventArgs e)
        {
            frmPaycheck pay = new frmPaycheck();
            this.Hide();
            pay.Show();
        }

        private void tsbtnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu main = new frmMainMenu();
            this.Hide();
            main.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e) // Navigation to the help form
        {
            Global.previousForm = "Quiz"; // Ensuring this page can be easily returned to from the help form
            frmHelp help = new frmHelp();
            help.Show();
            this.Hide();
        }
    }
}

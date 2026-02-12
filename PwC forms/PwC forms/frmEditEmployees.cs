using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace PwC_forms
{
    public partial class frmEditEmployees : Form
    {
        public frmEditEmployees()
        {
            InitializeComponent();

        }
        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu MMenu = new frmMainMenu(); // instantiates new form
            this.Hide(); // hide this form
            MMenu.Show(); // show newly instantiated form
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Employee temp = new Employee(); // creates a new employee with the class
            List<string> errors = new List<string>(); //creates a list to save any errors

            if (string.IsNullOrWhiteSpace(txtForename.Text)) //checks data has been entered for the forename
            {
                errors.Add("Please enter a forename"); //error message added to a list
            }
            else
            {
                bool okFlag = true;
                for (int i = 0; i < txtForename.Text.Length; i++) // loop through the string
                {
                    if (Char.IsDigit(txtForename.Text[i])) // Type check each character
                    {
                        okFlag = false; // Signal to the following if statement
                        break; // Breaks loop, saving time if there is one anomaly
                    }
                }
                if (okFlag)
                {
                    temp.forename = txtForename.Text; // Else, save the forename entered to the employee object 'temp'
                }
                else
                {
                    errors.Add("Please enter a valid forename (No digits).");
                }
            }

            if (string.IsNullOrWhiteSpace(txtSurname.Text)) // Checks if data has been entered for the surname
            {
                errors.Add("Please enter a surname"); // Error message added
            }
            else
            {
                bool okFlag = true;
                for (int i = 1; i < txtSurname.Text.Length; i++) // loop through the string
                {
                    if (Char.IsDigit(txtSurname.Text[i])) // Type check each character
                    {
                        okFlag = false; // Signal to the following if statement
                        break; // Breaks loop, saving time if there is one anomaly
                    }
                }
                if (okFlag == true)
                {
                    temp.surname = txtSurname.Text;
                }
                else
                {
                    errors.Add("Please enter a valid surname (No digits).");
                }
            }

            bool usernameFound = false;
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) // If username box is left empty
            {
                if (string.IsNullOrWhiteSpace(txtForename.Text) ||
                     string.IsNullOrWhiteSpace(txtSurname.Text) ||
                     txtForename.Text.Any(char.IsDigit) ||
                     txtSurname.Text.Any(char.IsDigit)) // Avoids an error wherein the construction of a username is attempted and failed.
                {
                    txtUsername.Text = null; // If one of the name boxes don't have data entered, don't create a username.
                }
                else
                {
                    char firstLetter = char.ToLower(temp.forename[0]); // Get the first char from forename and convert to lower case
                    Random rand = new Random(); // Initialize random number generator
                    string potentialUsername; // Temporary variable for building the username

                    do
                    {
                        usernameFound = false; // Reset flag
                        int randomNum = rand.Next(100, 1000); // Generate a random 3-digit number
                        potentialUsername = firstLetter + temp.surname.ToLower() + randomNum; // Create a potential username

                        using (StreamReader reader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + "employees.txt")) // Access the text file
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null) // Read the file line by line
                            {
                                // Compare each line with the potential username
                                if (line.Trim().Equals(potentialUsername, StringComparison.OrdinalIgnoreCase))
                                {
                                    usernameFound = true; // Username already exists, break to re-generate
                                    break;
                                }
                            }
                        }

                    } while (usernameFound); // Repeat if username already exists

                    txtUsername.Text = potentialUsername; // Assign the unique username to the text box
                    temp.username = txtUsername.Text; // Finally, assign the text box value to temp.username
                }
            }
            else // if a custom username has been entered
            {
                string potentialUsername = txtUsername.Text; 
                using (StreamReader reader = new StreamReader(AppDomain.CurrentDomain.BaseDirectory + "employees.txt")) // Access the text file
                {
                    string line;
                    while ((line = reader.ReadLine()) != null) // Read the file line by line
                    {
                        // Compare each line with the potential username
                        if (line.Trim().Equals(potentialUsername, StringComparison.OrdinalIgnoreCase))
                        {
                            usernameFound = true; // Username already exists, break to re-generate
                            break;
                        }
                    }
                }
                if (usernameFound)
                {
                    errors.Add("Username already in use."); // Add the error to the list
                }
                else
                {
                    temp.username = potentialUsername; // Else, the potential username becomes the new employee username
                }
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                errors.Add("Please enter an address"); // Add the error to the list
            }
            else
            {
                temp.address = txtAddress.Text; // Else, the address is used
            }

            if (txtTelNo.Text.Length != 11) // Validation/Length check
            {
                errors.Add("Please enter a valid Telephone Number"); // Add the error to the list
            }
            else
            {
                bool okFlag = true; // Used in checking if TelNo is a valid data-type
                for(int i = 0; i < txtTelNo.Text.Length; i++) // loop through the string
                {
                    if (!Char.IsDigit(txtTelNo.Text[i])) // Type check each character
                    {
                        okFlag = false; // Signal to the following if statement
                        break; // Breaks loop, saving time if there is one anomaly
                    }
                }
                if (okFlag == false) // Checks the okFlag
                {
                    errors.Add("Please enter a valid Telephone Number"); // Add the error to the list
                }
                else
                {
                    temp.telNo = txtTelNo.Text; //  Else, the telephone number is used
                }
            }

            if (cmbEducation.SelectedIndex == -1) // Checks if a value from the combo box is used
            {
                errors.Add("Please enter your education"); // Add error to the list
            }
            else
            {
                temp.education = cmbEducation.Text; // Else, the education is used
            }

            if (cmbExperience.SelectedIndex == -1)
            {
                errors.Add("Please enter your experience"); // Add error to the list
            }
            else
            {
                temp.YrsExperience = cmbExperience.Text; // Else, the experience is used
            }

            if (errors.Count > 0)
            {
                string message = string.Join(Environment.NewLine, errors); //
                MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Display list of errors in a message box
            }
            else
            {
                temp.salary = temp.calculateSalary(); // Salary calculation

                // Save new employee
                temp.EmployeeID = Global.EmployeeList.Count + 1; //create employee ID
                Global.EmployeeList.Add(temp); //adds to the employee list
                Global.saveDetails(); //save the entire list to the external text file "employees.txt"

                // Message containing relevant details for the user
                MessageBox.Show("New employee " + temp.forename + " " + temp.surname + " added. Their username is " + temp.username + ". Their starting salary is £" + temp.salary);

                frmMainMenu mainMenu = new frmMainMenu(); // Navigate automatically back to the main menu
                this.Hide();
                mainMenu.Show();
            }
        }

        private void btnMainMenu_Click_1(object sender, EventArgs e) // Drop-down buttons navigation
        {
            frmMainMenu MMenu = new frmMainMenu();
            this.Hide();
            MMenu.Show();
        }

        private void btnRemoveEmp_Click(object sender, EventArgs e)
        {
            frmRemoveEmployees remove = new frmRemoveEmployees();
            this.Hide();
            remove.Show();
        }

        private void tsbtnReports_Click(object sender, EventArgs e)
        {
            frmReports reports = new frmReports();
            this.Hide();
            reports.Show();
        }

        private void tsbtnRemoveEmployees_Click(object sender, EventArgs e)
        {
            frmEditEmployees ee = new frmEditEmployees();
            this.Hide();
            ee.Show();
        }

        private void tsbtnQuiz_Click(object sender, EventArgs e)
        {
            frmEmployeeQuiz eq = new frmEmployeeQuiz();
            this.Hide();
            eq.Show();
        }

        private void tsbtnMedicalForm_Click(object sender, EventArgs e)
        {
            frmMedicalForm medfrm = new frmMedicalForm();
            this.Hide();
            medfrm.Show();
        }

        private void tsbtnPaycheck_Click(object sender, EventArgs e)
        {
            frmPaycheck paycheck = new frmPaycheck();
            this.Hide();
            paycheck.Show();
        }

        private void tsbtnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu main = new frmMainMenu();
            this.Hide();
            main.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e) // Navigation to the help form
        {
            Global.previousForm = "Add/Edit"; // Ensuring this form can be returned to from the help form 
            frmHelp help = new frmHelp();
            this.Hide();
            help.Show();
        }
    }
}

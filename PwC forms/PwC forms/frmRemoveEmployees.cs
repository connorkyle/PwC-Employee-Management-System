using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace PwC_forms
{
    public partial class frmRemoveEmployees : Form
    {
        Employee temp = new Employee();
        public frmRemoveEmployees()
        {
            InitializeComponent();
        }
        private int? selectedEmployeeID = null; // Holds the EmployeeID of the selected employee
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text; 
                Employee temp = Global.EmployeeList.FirstOrDefault(emp => emp.username == search);
                for (int i = 0; i < Global.EmployeeList.Count; i++) // Loop through the employee list
                {
                    if (search == Global.EmployeeList[i].username) // If the search matches one of the usernames in the list
                    {
                        temp = Global.EmployeeList[i]; // The employee object uses the details of the employee in the list
                    }
                    break; // Stop when the employee is found
                }

                if (temp != null)
                {
                    // Populate the form with employee details
                    txtForename.Text = temp.forename;
                    txtSurname.Text = temp.surname;
                    txtAddress.Text = temp.address;
                    txtTelNo.Text = temp.telNo;
                    cmbYrsExperience.Text = temp.YrsExperience;
                    cmbEducation.Text = temp.education;
                    txtUsername.Text = temp.username;
                    lblSalary1.Text = $"£{Convert.ToString(temp.salary)}";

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
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Ensure that an employee was selected
            if (selectedEmployeeID == null)
            {
                MessageBox.Show("No employee selected. Please search for an employee before saving.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Employee temp = Global.EmployeeList.FirstOrDefault(emp => emp.EmployeeID == selectedEmployeeID);

            if (temp == null)
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validation
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtForename.Text)) // Presence check on forename
            {
                errors.Add("Please enter a forename."); // Add error to the list
            }
            else if (txtForename.Text.Any(char.IsDigit)) // If the string contains digits
            {
                errors.Add("Please enter a valid forename (no digits)."); // Add different error for different validation
            }
            else
            {
                temp.forename = txtForename.Text; // Else, proceed with forename.
            }

            if (string.IsNullOrWhiteSpace(txtSurname.Text)) // Presence check on surname
            {
                errors.Add("Please enter a valid surname."); // Add error to the list
            }
            else if (txtSurname.Text.Any(char.IsDigit)) // If the string contains digits
            {
                errors.Add("Please enter a valid surname (no digits)."); // Add different error for different validation
            }
            else
            {
                temp.surname = txtSurname.Text; // Else, proceed with surname.
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text)) // Presence check on Address
            {
                errors.Add("Please enter an address."); // Add error to the list
            }
            else
            {
                temp.address = txtAddress.Text; // Else, proceed to use address.
            }

            if (txtTelNo.Text.Length != 11 || !long.TryParse(txtTelNo.Text, out _)) // Length/Presence/Type check used for telephone number
            {
                errors.Add("Please enter a valid phone number (11 DIGITS)."); // Add error to the list
            }
            else
            {
                temp.telNo = txtTelNo.Text; // Else, proceed with telephone number
            }

            if (cmbYrsExperience.SelectedIndex == -1) // Check that a listed value is selected
            {
                errors.Add("Please select a value for Years of Experience."); // Add error to the list
            }
            else
            {
                temp.YrsExperience = cmbYrsExperience.Text; // Else, proceed with the years of experience submitted
            }

            if (cmbEducation.SelectedIndex == -1) // Check tha a listed value is selected
            {
                errors.Add("Please select a value for education."); // Add the error to the list
            }
            else
            {
                temp.education = cmbEducation.Text; // Else, proceed with the education option selected
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text)) // If username box is empty
            {
                // Check if both forename and surname are present and contain only letters
                if (!string.IsNullOrWhiteSpace(txtForename.Text) &&
                    !string.IsNullOrWhiteSpace(txtSurname.Text) &&
                    !txtForename.Text.Any(char.IsDigit) &&
                    !txtSurname.Text.Any(char.IsDigit))
                {
                    char firstLetter = char.ToLower(txtForename.Text[0]); // Get first letter of forename
                    Random rand = new Random(); // Initialize random number generator
                    string potentialUsername;
                    bool usernameFound;

                    List<string> existingUsernames = new List<string>();

                    // Read all existing usernames from the file first
                    string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees.txt");
                    if (File.Exists(filePath))
                    {
                        existingUsernames = File.ReadAllLines(filePath).Select(line => line.Trim()).ToList();
                    }

                    // Generate a unique username
                    do
                    {
                        usernameFound = false; // Reset flag
                        int randomNum = rand.Next(100, 1000); // Generate a random 3-digit number
                        potentialUsername = firstLetter + txtSurname.Text.ToLower() + randomNum; // Create username

                        // Check if username already exists
                        if (existingUsernames.Contains(potentialUsername, StringComparer.OrdinalIgnoreCase))
                        {
                            usernameFound = true; // Username exists, regenerate
                        }

                    } while (usernameFound); // Repeat until a unique username is found

                    txtUsername.Text = potentialUsername; // Assign the unique username
                    temp.username = potentialUsername; // Assign to the employee object
                }
                else
                {
                    txtUsername.Text = null; // Clear the username field if input is invalid
                }
            }
            else if (txtUsername.Text != temp.username) // If the username has been changed by the user
            {
                bool usernameFound = false;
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
                    errors.Add("Username already in use."); // Add error to the list
                }
                else
                {
                    temp.username = potentialUsername; // Else, use the new username
                }
            }
            else // If there have been no changes to the username
            {
                temp.username = txtUsername.Text;
            }

            if (errors.Count > 0) // If there are errors, display the list in a message box
            {
                string message = string.Join(Environment.NewLine, errors);
                MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Exit if there are validation errors
            }

            temp.salary = temp.calculateSalary(); // Salary re-calculation

            // Save changes
            Global.saveDetails(); // This saves to the external text file
            MessageBox.Show("Changes saved for " + temp.forename + " " + temp.surname + ". Their username is "+ temp.username+". Their salary is £" + temp.salary); // Confirmation message

            // Navigate back to the main menu automatically
            frmMainMenu mainMenu = new frmMainMenu();
            this.Hide();
            mainMenu.Show();
        }
        
        private void btnRemove_Click(object sender, EventArgs e)
        {
            try 
            {
                string Username = txtSearch.Text;

                bool employeeFound = false;
                for (int i = 0; i < Global.EmployeeList.Count; i++) // Looping through the employee list
                {
                    if (Global.EmployeeList[i].username == Username) // Check if username matches one in the list
                    {
                        Global.EmployeeList.RemoveAt(i); //remove the employee from the list
                        employeeFound = true; // Flag shows true for following 'if' statement.
                        break;
                    }
                }
                if (employeeFound)
                {
                    Global.saveDetails(); // Call the method to save the updated list back to the file
                    MessageBox.Show("Employee removed successfully."); // Confirmation message feedback
                    frmMainMenu mainMenu = new frmMainMenu(); // Navigates back to the main menu automatically
                    this.Hide();
                    mainMenu.Show();
                }
                else // If the employee is not found
                {
                    MessageBox.Show("Employee not found."); // Feedback to notify user
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}"); // Feedback in case of generic errors
            }
        }

        private void btnBack_Click(object sender, EventArgs e) // Navigation back to the Edit Employees form
        {
            frmEditEmployees frm = new frmEditEmployees();
            this.Hide();
            frm.Show();
        }

        private void btnMainMenu_Click(object sender, EventArgs e) // Navigation back to the main menu
        {
            frmMainMenu frm = new frmMainMenu();
            this.Hide();
            frm.Show();
        }

        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Toolstrip drop-down menu navigation
        {
            frmEditEmployees frm = new frmEditEmployees();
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

        private void tsbtnPaycheck_Click(object sender, EventArgs e)
        {
            frmPaycheck frm = new frmPaycheck();
            this.Hide();
            frm.Show();
        }

        private void tsbtnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu frm = new frmMainMenu();
            this.Hide();
            frm.Show();
        }

        private void tsbtnHelp_Click(object sender, EventArgs e) // Help form navigation
        {
            Global.previousForm = "Remove/Edit"; // Ensures this form can be returned to from the help form.
            frmHelp help = new frmHelp();
            help.Show();
            this.Hide();
        }
    }
}



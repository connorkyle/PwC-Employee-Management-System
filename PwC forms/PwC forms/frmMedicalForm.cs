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
    public partial class frmMedicalForm : Form
    {
        Employee temp = new Employee();
        public frmMedicalForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtSearch.Text; // Assigning a variable to make more understandable
                
                for (int i = 0; i < Global.EmployeeList.Count; i++) // Loop through employee list
                {
                    if (search == Global.EmployeeList[i].username) // Comparing search to employee names
                    {
                        temp = Global.EmployeeList[i]; // Assigning all attributes to the employee object
                        lblName.Text = $"{temp.forename} {temp.surname}"; // Populating form with employee name
                        break; // Ensures the loop doesn't continue if an employee is found
                    }
                    else // If no employee is found
                    {
                        MessageBox.Show("Couldn't find the employee you were looking for. Please try again."); // Feedback for the user
                    }
                }
            }
            catch (Exception ex) // Generic error catching
            {
                MessageBox.Show("Please enter a valid employee username");
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu(); // Instantiate new menu
            this.Hide(); // Hide this form
            mainMenu.Show(); // Show newly instantiated object
        }

        private void chkMedications_CheckedChanged(object sender, EventArgs e)
        {
            // All check-boxes toggle the visibility of the textbox based on the checkbox's Checked property
            txtMedications.Visible = chkMedications.Checked;
        }

        private void chkFamilyMedHistory_CheckedChanged(object sender, EventArgs e)
        {
            txtFamilyMedHistory.Visible = chkFamilyMedHistory.Checked;
        }

        private void chkAllergies_CheckedChanged(object sender, EventArgs e)
        {
            txtAllergies.Visible = chkAllergies.Checked;
        }

        private void chkExtras_CheckedChanged(object sender, EventArgs e)
        {
            txtExtras.Visible = chkExtras.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<string> errors = new List<string>(); // creating an error list

            if (String.IsNullOrWhiteSpace(txtSearch.Text)) // If an employee was not searched
            {
                errors.Add("Please apply details to an employee."); // Adding error message to list of errors
            }
            if (txtMedications.Visible && string.IsNullOrWhiteSpace(txtMedications.Text)) // If a text box is visible and empty
            {
                errors.Add("Please give more details of medications."); // Ensure the user provides additional details if a box is checked
            }
            if (txtFamilyMedHistory.Visible && string.IsNullOrWhiteSpace(txtFamilyMedHistory.Text))
            {
                errors.Add("Please give more details of any genetic illness in your family.");
            }
            if (txtAllergies.Visible && string.IsNullOrWhiteSpace(txtAllergies.Text))
            {
                errors.Add("Please further detail your allergies.");
            }
            if (txtExtras.Visible && string.IsNullOrWhiteSpace(txtExtras.Text))
            {
                errors.Add("Please outline any additional details.");
            }
            if (cmbBloodType.SelectedItem == null) // If a value from the combo box was not selected
            {
                errors.Add("Please enter a valid Blood Type.");
            }
            if (!rdChronicYes.Checked && !rdChronicNo.Checked) // If neither radio button was checked
            {
                errors.Add("Please select a value for chronic illness.");
            }
            if (!rdPreviousYes.Checked && !rdPreviousNo.Checked)
            {
                errors.Add("Please select a value for previous surgeries.");
            }

            // If there are errors, display them and return
            if (errors.Count > 0)
            {
                string message = string.Join(Environment.NewLine, errors);
                MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (temp != null)
            {
                // Build medical details string once
                temp.medical = $"Medications: {txtMedications.Text}, " +
                                           $"Family Medical History: {txtFamilyMedHistory.Text}, " +
                                           $"Allergies: {txtAllergies.Text}, " +
                                           $"Extra Details: {txtExtras.Text}, " +
                                           $"Blood Type: {cmbBloodType.Text}, ";

                // Add Chronic Illness and Previous Surgeries
                temp.medical += $"Chronic Illness: {(rdChronicYes.Checked ? "Yes" : "No")}, " +
                                            $"Previous Surgeries: {(rdPreviousYes.Checked ? "Yes" : "No")}";

                // Save employee details
                Global.saveDetails();

                // Confirmation message
                MessageBox.Show("New medical details have been saved for " + temp.forename + ".", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);// Why isn't temp.forename actually showing in the message?

                // Hide current form and return to main menu
                this.Hide();
                frmMainMenu MMenu = new frmMainMenu();
                MMenu.Show();
            }
            else // Catching errors
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Toolstrip navigation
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
            frmReports rep = new frmReports();
            this.Hide();
            rep.Show();
        }

        private void tsbtnQuiz_Click(object sender, EventArgs e)
        {
            frmEmployeeQuiz q = new frmEmployeeQuiz();
            this.Hide();
            q.Show();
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
            Global.previousForm = "Medical"; // Global variable changed to keep track, allowing the user to easily navigate back to this form from the help form
            frmHelp help = new frmHelp();
            this.Hide();
            help.Show();
        }
    }
}

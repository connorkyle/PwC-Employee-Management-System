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
    public partial class frmMainMenu : Form /* This form has little purpose other than button click events that
                                             * take the user to other forms in the application. */
    {
        public frmMainMenu()
        {
            InitializeComponent();
        }

        private void btnEditEmployees_Click(object sender, EventArgs e) // When button is pressed, it will navigate
        {
            this.Hide(); //Hides the current form
            frmEditEmployees frmEditEmployees = new frmEditEmployees(); // Creates a new instance of the form to navigate to
            frmEditEmployees.Show(); // Makes the new form visible to interact with
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmReports frmReports = new frmReports();
            frmReports.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmEmployeeQuiz frmEmployeeQuiz = new frmEmployeeQuiz();
            frmEmployeeQuiz.Show();
        }

        private void btnMedicalForm_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmMedicalForm MedForm = new frmMedicalForm();
            MedForm.Show();
        }

        private void button3_Click(object sender, EventArgs e) //Exit button
        {

            this.Hide();
            frmLogin login = new frmLogin();
            login.Show();
        }

        private void FrmPaycheck_Click(object sender, EventArgs e)
        {
            frmPaycheck frmPaycheck = new frmPaycheck();
            this.Hide();
            frmPaycheck.Show();
        }

        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Controls for the tool strip buttons are the same
        {
            frmEditEmployees ee = new frmEditEmployees();
            ee.Show();
            this.Hide();
        }

        private void tsbtnRemoveEmployees_Click(object sender, EventArgs e)
        {
            frmRemoveEmployees re = new frmRemoveEmployees();
            re.Show();
            this.Hide();
        }
        
        private void tsbtnReports_Click(object sender, EventArgs e)
        {
            frmReports frmReports = new frmReports();
            frmReports.Show();
            this.Hide();
        }

        private void tsbtnQuiz_Click(object sender, EventArgs e)
        {
            frmEmployeeQuiz frmEmployeeQuiz = new frmEmployeeQuiz();
            frmEmployeeQuiz.Show();
            this.Hide();
        }

        private void tsbtnMedicalForm_Click(object sender, EventArgs e)
        {
            frmMedicalForm frmMedicalForm = new frmMedicalForm();
            frmMedicalForm.Show();
            this.Hide();
        }

        private void tsbtnPaycheck_Click(object sender, EventArgs e)
        {
            frmPaycheck frmPaycheck = new frmPaycheck();
            frmPaycheck.Show();
            this.Hide();
        }

        private void tsbtnDarkMode_Click(object sender, EventArgs e) /* Unused code for a dark mode feature. This was never implemented
                                                                      * or made for other forms. */
        {
            if (Global.DarkMode == true)
            {
                Global.DarkMode = false;
                // Background, logo and button colour will change.
                
            }
            else 
            {
                Global.DarkMode = true;
                // Background, logo and button colour will change.
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e) // Opens the help form.
        {
            Global.previousForm = "Main Menu"; //Sets the value so this form is easily returned to from help.
            frmHelp help = new frmHelp();
            help.Show();
            this.Hide();
        }
    }
}

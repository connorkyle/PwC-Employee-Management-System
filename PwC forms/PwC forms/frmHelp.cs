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
    public partial class frmHelp : Form
    {
        public frmHelp()
        {
            InitializeComponent();
        }
        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Tool strip drop-down navigation
        {
            frmEditEmployees edit = new frmEditEmployees(); // Create new instance of intended form
            edit.Show(); // Show newly instantiated form
            this.Hide(); // Hide this form
        }

        private void tsbtnRemoveEmployees_Click(object sender, EventArgs e)
        {
            frmRemoveEmployees edit = new frmRemoveEmployees();
            edit.Show();
            this.Hide();
        }

        private void tsbtnQuiz_Click(object sender, EventArgs e)
        {
            frmEmployeeQuiz quiz = new frmEmployeeQuiz();
            quiz.Show();
            this.Hide();
        }

        private void tsbtnMedicalForm_Click(object sender, EventArgs e)
        {
            frmMedicalForm med = new frmMedicalForm();
            med.Show();
            this.Hide();
        }

        private void tsbtnPaycheck_Click(object sender, EventArgs e)
        {
            frmPaycheck paycheck = new frmPaycheck();
            paycheck.Show();
            this.Hide();
        }

        private void tsbtnMainMenu_Click(object sender, EventArgs e)
        {
            frmMainMenu main = new frmMainMenu();
            main.Show();
            this.Hide();
        }
        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReports reports = new frmReports();
            reports.Show();
            this.Hide();
        }

        private void frmHelp_Load(object sender, EventArgs e)
        {
            pnlRemoveEmployees.Hide(); // Hide all panels upon loading
            pnlReports.Hide();
            pnlEditEmployees.Hide();
            pnlMainMenu.Hide();
            pnlMedical.Hide();
            pnlPaycheck.Hide();
            pnlQuiz.Hide();
            switch (Global.previousForm) // To display the panel relating to the form the user navigated from previously
            {
                case "Main Menu": // If the previous form was the main menu
                    pnlMainMenu.BringToFront(); // Change z-order for the panel to ensure it appears
                    pnlMainMenu.Show(); // Show the panel
                    break;
                case "Reports": // If the previous form was the reports form
                    pnlReports.BringToFront();
                    pnlReports.Show();
                    break;
                case "Medical": // If the previous form was the medical form
                    pnlMedical.BringToFront();
                    pnlMedical.Show();
                    break;
                case "Quiz": // If the previous form was the quiz sign-in form
                    pnlQuiz.BringToFront();
                    pnlQuiz.Show();
                    break;
                case "Add/Edit": // If the previous form was the form in which the user can add employees
                    pnlEditEmployees.BringToFront();
                    pnlEditEmployees.Show();
                    break;
                case "Remove/Edit": // If the previous form was the one in which the user can edit and remove employees
                    pnlRemoveEmployees.BringToFront();
                    pnlRemoveEmployees.Show();
                    break;
                case "Paycheck": // If the previous form was the paycheck
                    pnlPaycheck.BringToFront();
                    pnlPaycheck.Show();
                    break;
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e) // Navigation straight back to the main menu
        {
            frmMainMenu menu = new frmMainMenu();
            menu.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e) // Navigation back to the previous form
        {
            switch (Global.previousForm)
            {
                case "Main Menu": // If the previous form was the main menu
                    frmMainMenu menu = new frmMainMenu();
                    menu.Show();
                    this.Hide();
                    break;
                case "Reports": // If the previous form was the reports form
                    frmReports reports = new frmReports();
                    reports.Show();
                    this.Hide();
                    break;
                case "Medical": // If the previous form was the medical form
                    frmMedicalForm med = new frmMedicalForm();
                    med.Show();
                    this.Hide();
                    break;
                case "Quiz": // If the previous form was the quiz sign-in form
                    frmEmployeeQuiz quiz = new frmEmployeeQuiz();
                    quiz.Show();
                    this.Hide();
                    break;
                case "Add/Edit": // If the previous form was the form in which the user can add employees
                    frmEditEmployees edit = new frmEditEmployees();
                    edit.Show();
                    this.Hide();
                    break;
                case "Remove/Edit": // If the previous form was the one in which the user can edit and remove employees
                    frmRemoveEmployees Edit = new frmRemoveEmployees();
                    Edit.Show();
                    this.Hide();
                    break;
                case "Paycheck": // If the previous form was the paycheck
                    frmPaycheck paycheck = new frmPaycheck();
                    paycheck.Show();
                    this.Hide();
                    break;
            }
        }
    }
}

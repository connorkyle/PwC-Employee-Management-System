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
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();
        }
        
        private void frmReports_Load(object sender, EventArgs e)
        {
            pnlContactNo.Hide(); // Hides all panels upon form loading.
            panel1.Hide();
            panel2.Hide();
            panel3.Hide();
            panel4.Hide();
            panel5.Hide();
        }
        private void btnMainMenu_Click(object sender, EventArgs e) // Button navigation to the menu
        {
            frmMainMenu mainMenu = new frmMainMenu();
            this.Hide();
            mainMenu.Show();
        }

        private void btnGroups_Click(object sender, EventArgs e) 
        {
            lblHeading.Text = "Employee Group Lists";
            panel1.BringToFront(); // Changes z-order to ensure the panel visibility
            panel1.Visible = true; // Making the intended panel visible
            panel2.Visible = false;
            panel3.Visible = false;
            pnlContactNo.Visible = false; // disabling visibility of any other panels that might be open
            panel4.Visible = false;
            panel5.Visible = false;

            // Clear the list boxes before adding new data
            lstB.Items.Clear();
            lstA.Items.Clear();
            lstI.Items.Clear();

            for (int i = 0; i < Global.EmployeeList.Count; i++)
            {
                if (Global.EmployeeList[i].salary < 30000) // Ranking employees based on their salaries
                {
                    lstB.Items.Add($"{Global.EmployeeList[i].EmployeeID}: {Global.EmployeeList[i].forename} {Global.EmployeeList[i].surname}"); // Rank for salaries less than 30000
                }
                else if (Global.EmployeeList[i].salary < 35000)
                {
                    lstA.Items.Add($"{Global.EmployeeList[i].EmployeeID}: {Global.EmployeeList[i].forename} {Global.EmployeeList[i].surname}"); // Rank for salaries less than 35000
                }
                else
                {
                    lstI.Items.Add($"{Global.EmployeeList[i].EmployeeID}: {Global.EmployeeList[i].forename} {Global.EmployeeList[i].surname}"); // Rank salaries 35000 and higher
                }
            }
        }
        private void btnQual_Click(object sender, EventArgs e)
        {
            lblHeading.Text = "Employees Sorted by Qualification";
            panel3.BringToFront(); // Changes z-order to ensure the panel visibility
            pnlContactNo.Visible = false;
            panel5.Visible = false;
            panel1.Visible = false;
            panel3.Visible = true; // Making the intended panel visible
            panel4.Visible = false; // disabling any other panels that may be visible

            // Clear the list boxes before adding new data
            lst1.Items.Clear();
            lst2.Items.Clear();

            for (int i = 0; i < Global.EmployeeList.Count; i++)
            {
                switch (Global.EmployeeList[i].education) // 'switch' is used instead of 'if' statement to improve performance
                {
                    case "PHD": // if the degree is PhD then add them to the PhD list
                        lst1.Items.Add($"{Global.EmployeeList[i].EmployeeID}: {Global.EmployeeList[i].forename} {Global.EmployeeList[i].surname}");
                        break;
                    case "Masters": // if the degree is Masters then add them to the Masters list
                        lst2.Items.Add($"{Global.EmployeeList[i].EmployeeID}: {Global.EmployeeList[i].forename} {Global.EmployeeList[i].surname}");
                        break;
                }
            }
        } 
        private void btnContactNo_Click(object sender, EventArgs e)
        {
            lblHeading.Text = "Employees Contact Information";

            // Ensure other panels are hidden
            panel1.Hide();
            panel2.Hide();
            panel3.Hide();
            panel4.Hide();
            

            // Set panel5 to visible
            panel5.Show();

            // Bring panel5 to the front after setting it visible
            panel5.BringToFront();

            // Clear the list box before adding new data
            lstTelNo.Items.Clear();

            for (int i = 0; i < Global.EmployeeList.Count; i++)
            {
                lstTelNo.Items.Add($"{Global.EmployeeList[i].telNo}: {Global.EmployeeList[i].forename} {Global.EmployeeList[i].surname}");
            }
        }
        private List<Employee> rankedByScores = new List<Employee>();
        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            lblHeading.Text = "Leaderboard";
            lstLeaderboard.Items.Clear(); // Clear the list box before adding new data
            panel4.BringToFront(); // Changes z-order to ensure the panel visibility
            panel4.Visible = true; // Making the intended panel visible
            pnlContactNo.Visible = false; // disabling any other panels that may be visible
            panel2.Visible = false;
            panel1.Visible = false;
            panel3.Visible = false;

            // Clear and populate the rankedByScores list
            rankedByScores.Clear();
            rankedByScores.AddRange(Global.EmployeeList);

            // Sort by quizScore in descending order
            rankedByScores = rankedByScores.OrderByDescending(x => x.quizScore).ToList();

            // Populate the leaderboard
            foreach (var employee in rankedByScores)
            {
                lstLeaderboard.Items.Add($"{employee.username}, Score: {employee.quizScore}");
            }
        }
        private void tsbtnAddEmployees_Click(object sender, EventArgs e) // Tool strip navigation buttons
        {
            frmEditEmployees edit = new frmEditEmployees(); // new instance of the class
            this.Hide(); // hide this page
            edit.Show(); // show newly instantiated form
        }

        private void tsbtnRemoveEmployees_Click(object sender, EventArgs e)
        {
            frmRemoveEmployees remove = new frmRemoveEmployees();
            this.Hide();
            remove.Show();
        }

        private void tsbtnQuiz_Click(object sender, EventArgs e)
        {
            frmEmployeeQuiz quiz = new frmEmployeeQuiz();
            this.Hide();
            quiz.Show();
        }

        private void tsbtnMedicalForm_Click(object sender, EventArgs e)
        {
            frmMedicalForm medicalForm = new frmMedicalForm();
            this.Hide();
            medicalForm.Show();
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

        private void toolStripButton1_Click(object sender, EventArgs e) // Link to the help form
        {
            Global.previousForm = "Reports"; // Allows this form to be navigated back to from the help form
            frmHelp help = new frmHelp();
            help.Show();
            this.Hide();
        }
    }
}
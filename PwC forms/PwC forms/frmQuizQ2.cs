using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PwC_forms
{
    public partial class frmQuizQ2 : Form
    {
        public frmQuizQ2()
        {
            InitializeComponent();
            tmrQ2TimeLeft.Start(); // Starts timer
        }
        // Find the current employee using their unique identifier (currentplayerUsername)
        Employee temp = Global.EmployeeList.FirstOrDefault(emp => emp.username == Global.currentplayerUsername);
        private DragDropQuestion Question;
        private void frmQuizQ2_Load(object sender, EventArgs e)
        {
            if (temp == null) // Error catching
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Error message

                // Automatically navigate back to the main menu
                frmMainMenu mainMenu = new frmMainMenu(); // Create new instance of main menu
                mainMenu.Show(); // Show newly instantiated object
                this.Close(); // Close this form
            }
            lblScore.Text = Global.currentplayerScore.ToString(); // Populating form with details of the current player
            lblName.Text = temp.forename + " " + temp.surname; // Using employee details

            Question = Global.shuffledDragDrops[Global.currentQuestionNo]; // Declaring which question from the shuffled list will be used
            lblQuestion.Text = Question.Question; // Populating with question details
            lblQuestionNo.Text = $"Question {Convert.ToString(Global.currentQuestionNo + 1)}"; // Displaying question number, '+1' to account for 0-indexing
            
            // Create a list containing the answers
            var answers = new List<string>
            {
                Question.Answer1,
                Question.Answer2,
                Question.Answer3,
            };
            answers = answers.OrderBy(a => Guid.NewGuid()).ToList(); // Shuffle the answers
            lblAns1.Text = answers[0]; // Assign each answer to a draggable label
            lblAns2.Text = answers[1];
            lblAns3.Text = answers[2];
            
            // Hide the extra labels if they don't display anything
            if (String.IsNullOrWhiteSpace(Question.Elab1))
            {
                lblElab1.Visible = false;
            }
            else
            {
                lblElab1.Text = Question.Elab1;
            }
            if (String.IsNullOrWhiteSpace(Question.Elab2))
            {
                lblElab2.Visible = false;
            }
            else
            {
                lblElab2.Text = Question.Elab2;
            }
            if (String.IsNullOrWhiteSpace(Question.Elab3))
            {
                lblElab3.Visible = false;
            }
            else
            {
                lblElab3.Text = Question.Elab3;
            }
        }
        private void nextQuestion()
        {
            Global.currentQuestionNo++; // Increment question number
            if (Global.currentQuestionNo >= 10) // Threshold for advancing to text-based questions
            {
                frmQuizQ3 textbased = new frmQuizQ3(); // Navigate to Text-based questions
                textbased.Show();
                this.Hide();
            }
            else
            {
                frmQuizQ2 DragDrop = new frmQuizQ2(); // Continue to another drag-drop question
                DragDrop.Show();
                this.Hide();
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            nextQuestion();
        }

        int countdownTime = 15; // Declaring the amount of time left in the timer
        private void tmrQ2TimeLeft_Tick(object sender, EventArgs e)
        {
            countdownTime--; // Decrements every second
            lblTimeLeft.Text = "Time left: " + countdownTime; // To display time the player has left on the quiz
            progressBar1.Value = countdownTime; // Progress bar value shows the countdownTime

            if (countdownTime < 1) // When the countdown time reaches 0
            {
                tmrQ2TimeLeft.Stop(); // Stop timer
                MessageBox.Show("Your time ran out!"); // Message to notify that time ran out

                Global.currentQuestionNo++; // Automatically move on to next question
                nextQuestion();
            }
        }
        private void lblDraggable_MouseDown(object sender, MouseEventArgs e) // Clicking and holding on a draggable label
        {
            // The drag & drop operation is intialised
            lblAns2.DoDragDrop(lblAns2.Text, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void txtDropTarg_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text)) // If the label contains data
            { e.Effect = DragDropEffects.Copy; } // Copy the text onto the drop area
            else
            { e.Effect = DragDropEffects.None; }
        }

        private void txtDropTarg_DragDrop(object sender, DragEventArgs e) // When a draggable label is dropped over the drop area
        {
            lblDrop1.Text = e.Data.GetData(DataFormats.Text).ToString(); // Gets the text from the label
        }
        private void lblDrop2_DragDrop(object sender, DragEventArgs e)
        {
            lblDrop2.Text = e.Data.GetData(DataFormats.Text).ToString();
        }
        private void lblDrop2_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            { e.Effect = DragDropEffects.Copy; }
            else
            { e.Effect = DragDropEffects.None; }
        }

        private void lblDrop3_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            { e.Effect = DragDropEffects.Copy; }
            else
            { e.Effect = DragDropEffects.None; }
        }

        private void lblDrop3_DragDrop(object sender, DragEventArgs e)
        {
            lblDrop3.Text = e.Data.GetData(DataFormats.Text).ToString();
        }

        private void lblAns1_MouseDown(object sender, MouseEventArgs e)
        {
            lblAns1.DoDragDrop(lblAns1.Text, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void lblAns3_MouseDown(object sender, MouseEventArgs e)
        {
            lblAns3.DoDragDrop(lblAns3.Text, DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            tmrQ2TimeLeft.Stop(); // Stop the timer
            btnNext.Visible = true; // Allow the user to move on to the next question
            btnNext.Enabled = true;
            btnSubmit.Visible = false; // Do not allow the player to click the button twice
            btnSubmit.Enabled = false;

            if (lblDrop1.Text == Question.Answer1  // If all answers were dropped in the correct place
                && lblDrop2.Text == Question.Answer2 
                && lblDrop3.Text == Question.Answer3)
            {
                lblDrop3.BackColor = Color.Green; // All background colours turn green
                lblDrop2.BackColor = Color.Green;
                lblDrop1.BackColor = Color.Green;

                
                Global.currentplayerScore++; // Score increments
                picAnswer.Image = Properties.Resources.Correct;
                MessageBox.Show("Well done! This is the correct answer"); 

            }
            else
            {
                if (lblDrop1.Text != Question.Answer1) // Any incorrectly answered drops will highlight red
                {
                    lblDrop1.BackColor = Color.Red;
                }
                else
                {
                    lblDrop1.BackColor = Color.Green;
                }
                if (lblDrop2.Text != Question.Answer2)
                {
                    lblDrop2.BackColor = Color.Red;
                }
                else
                {
                    lblDrop2.BackColor = Color.Green;
                }
                if (!lblDrop3.Text.Equals(Question.Answer3))
                {
                    lblDrop3.BackColor = Color.Red;
                }
                else
                {
                    lblDrop3.BackColor = Color.Green;
                }
                picAnswer.Image = Properties.Resources.red; 
                btnNext.Visible = true; // Allow the user to proceed to the next question
                btnNext.Enabled = true;
                btnSubmit.Visible = false; // Make sure the user cannot submit twice
                btnSubmit.Enabled = false;

                MessageBox.Show($"Incorrect. The answer is {Question.Answer1} > {Question.Answer2} > {Question.Answer3}."); // Corrective message to the player
            }
        }
    }
}
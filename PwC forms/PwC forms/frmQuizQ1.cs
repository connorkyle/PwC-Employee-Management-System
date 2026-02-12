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
    public partial class frmQuizQ1 : Form
    {

        public frmQuizQ1()
        {
            InitializeComponent();
            tmrQ1TimeLeft.Start(); // Starts the timer for the question
        }

        // Find the current employee using their unique identifier (currentplayerUsername)
        Employee temp = Global.EmployeeList.FirstOrDefault(emp => emp.username == Global.currentplayerUsername);
        private multichoiceQuestions Question = new multichoiceQuestions(); // Class-level variable
        
        
        private void frmQuizQ1_Load(object sender, EventArgs e)
        {
            if (temp == null) // Error catching
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                frmMainMenu mainMenu = new frmMainMenu();
                mainMenu.Show();
                this.Hide();
            }
            else
            {
    
                lblName.Text = $"{temp.forename} {temp.surname}"; // Populating the form with certain details of the employee such as name
                lblScore.Text = Convert.ToString(Global.currentplayerScore); // Displaying the current player score

                Question = Global.shuffledQuestions[Global.currentQuestionNo]; // Taking the next question from the shuffled list
                lblQuestionNo.Text = $"Question {Global.currentQuestionNo + 1}"; // Displaying the current question number
                lblQuestion.Text = Question.Question; // Showing the question at the top of the form
                Random rand = new Random();
                int randQNo = rand.Next(15);

                // list the possible answers in the question class
                var answers = new List<string>
                {
                    Question.correctAnswer,
                    Question.wrongAnswer1,
                    Question.wrongAnswer2,
                    Question.wrongAnswer3
                };
                answers = answers.OrderBy(a => Guid.NewGuid()).ToList(); // Shuffle the answers

                // Set the random button texts
                btnAns1.Text = answers[0];
                btnAns2.Text = answers[1];
                btnAns3.Text = answers[2];
                btnAns4.Text = answers[3];
                lblQuestion.Text = Question.Question;
            }
        }
        public void wrong() // Method used when a question is answered wrong
        {
            
            tmrQ1TimeLeft.Stop(); // Stop the timer
            btnAns1.Enabled = false; // Disable all buttons so the user cannot answer again
            btnAns2.Enabled = false;
            btnAns3.Enabled = false;
            btnAns4.Enabled = false;
            picAnswer.Image = Properties.Resources.red; // Visual feedback - 'red' is a big red 'X'
            btnNext.Visible = true; // Allow the user to proceed

            MessageBox.Show("Incorrect. The answer is " + Question.correctAnswer); // Feedback stating the correct answer
        }

        public void correct() // Method used when a question is answered correct
        {
             
            tmrQ1TimeLeft.Stop(); // Stop the timer
            btnAns1.Enabled = false; // Disable all answer buttons so the user cannot answer again
            btnAns2.Enabled = false;
            btnAns3.Enabled = false;
            btnAns4.Enabled = false;

            Global.currentplayerScore++; // Increment the current player score by 1.
            btnNext.Visible = true; // Allow user to proceed
            picAnswer.Image = Properties.Resources.Correct; // Visual feedback - 'Correct' is a green tick
            MessageBox.Show("Well done! This is the correct answer"); // Feedback confirming the chosen answer was correct.
        }
        private void btnAns1_Click(object sender, EventArgs e) /* What will happen if a particular button is pressed.
                                                                  This is mostly the same for each answer button*/
        {
            if (btnAns1.Text == Question.correctAnswer) // If the text on the button contains the correct answer.
            {
                btnAns1.BackColor = Color.Green; // The button pressed will specifically turn green
                correct(); // Calling the 'correct' method from above
            }
            else // If the answer shown on the button's text is wrong
            {
                btnAns1.BackColor = Color.Red; // The button pressed will specifically turn red
                wrong(); // Calling the 'wrong' method from further above
            }
        }

        private void btnAns2_Click(object sender, EventArgs e)
        {
            if (btnAns2.Text == Question.correctAnswer)
            {
                btnAns2.BackColor = Color.Green;
                correct();
            }
            else
            {
                btnAns2.BackColor = Color.Red;
                wrong();
            }
        }

        private void btnAns3_Click(object sender, EventArgs e)
        {
            if (btnAns3.Text == Question.correctAnswer)
            {
                btnAns3.BackColor = Color.Green;
                correct();
            }
            else
            {
                btnAns3.BackColor = Color.Red;
                wrong();
            }
        }

        private void btnAns4_Click(object sender, EventArgs e)
        {
            if (btnAns4.Text == Question.correctAnswer)
            {
                btnAns4.BackColor = Color.Green;
                correct();
            }
            else
            {
                btnAns4.BackColor = Color.Red;
                wrong();
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            showNextQuestion();
        }

        public void showNextQuestion()
        {
            Global.currentQuestionNo++; // The question number increments by 1 as the next question is shown
            if (Global.currentQuestionNo >= 5) // The quiz questions have to pass a certain threshold
            {
                //Advancing to drag and drop questions
                frmQuizQ2 DragDrop = new frmQuizQ2(); // Instantiation of new form
                DragDrop.Show(); // Show next form
                this.Hide(); // Hide this form
            }
            else // If the question number is between 1 and 5
            {
                frmQuizQ1 frmQuizQ1 = new frmQuizQ1();
                frmQuizQ1.Show();
                this.Hide();
            }
        }
        int countdownTime = 15; // Declaring the amount of time left in the timer
        private void tmrLvl1TimeLeft_Tick(object sender, EventArgs e)
        {
            countdownTime--; // Decrements every second
            lblTimeLeft.Text = "Time left: " + countdownTime; // To display time the player has left on the quiz
            progressBar1.Value = countdownTime; // Progress bar value shows the countdownTime

            if (countdownTime < 1) // When the countdown time reaches 0
            {
                tmrQ1TimeLeft.Stop(); // Stop timer
                MessageBox.Show("Your time ran out!"); // Message to notify that time ran out

                showNextQuestion(); // Automatically move on to the next question
            }
        }
    }
}

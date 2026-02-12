using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PwC_forms
{
    public partial class frmQuizQ3 : Form
    {
        public frmQuizQ3()
        {
            InitializeComponent();
            tmrQ3TimeLeft.Start(); // Start timer
        }
        Employee temp = Global.EmployeeList.FirstOrDefault(emp => emp.username == Global.currentplayerUsername); // Carrying the employee object from previous question
        private multichoiceQuestions Question = new multichoiceQuestions(); // Creating a new question instance

        
        private void frmQuizQ3_Load(object sender, EventArgs e)
        {
            if (temp == null) // Error handling
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); // Error message

                frmMainMenu mainMenu = new frmMainMenu(); // Automatically navigate back to the menu
                mainMenu.Show();
                this.Close();
            }

            lblScore.Text = Convert.ToString(Global.currentplayerScore); // Displaying the score on the screen
            lblName.Text = temp.forename + " " + temp.surname; // Displaying the player's details
            if (Global.QuizCompleted) // Catching an error in case the question plays more than the necessary amount
            {
                this.Close();
            }
            else
            {
                Question = Global.shuffledQuestions[Global.currentQuestionNo-1]; // Taking the next question from the shuffled list
                lblQuestionNo.Text = $"Question {Global.currentQuestionNo + 1}"; // Displaying the current question number
                lblQuestion.Text = Question.Question; // Showing the question at the top of the form
            }
        }
        private const int MaxQuestions = 14; // Easily editable variable for the amount of questions to be asked
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (Global.currentQuestionNo >= MaxQuestions) // If the question number is greater than the max permitted questions
            {
                //end the quiz
                CompleteQuiz();
            }
            else
            {
                //show the next question
                ShowNextQuestion(new frmQuizQ3());
            } 
        }
        private void CompleteQuiz() // This is used when the quiz is completed
        {
            if (temp == null) // Error handling
            {
                MessageBox.Show("Employee not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update the employee's quiz score
            temp.quizScore = Global.currentplayerScore;
            // Update the employees salary based on the quiz score
            temp.salary = temp.calculateSalary();
            Global.QuizCompleted = true;

            // Completion message.
            MessageBox.Show("Well done, " + temp.forename + ", you have completed the quiz and your score was "
                             + Global.currentplayerScore + $"/15. The score has been saved.Your new salary is £{temp.salary}.");

            // Save the updated details to the external file
            Global.saveDetails();

            // Navigate back to the main menu
            frmMainMenu main = new frmMainMenu();
            main.Show();
            this.Hide();
        }

        private void ShowNextQuestion(Form nextForm) // Method to show the next question
        {
            Global.currentQuestionNo++;
            nextForm.Show();
            this.Hide();
        }

        int countdownTime = 15; // Declaring the amount of time left in the timer
        private void tmrQ3TimeLeft_Tick(object sender, EventArgs e)
        {
            countdownTime--; // Decrements by 1 every second
            lblTimeLeft.Text = "Time left: " + countdownTime; // To display the time the player has left on the quiz
            progressBar1.Value = countdownTime; // Showing the time remaining on the progress bar at the top of the form
            if (countdownTime < 1) // When the timer reaches zero
            {
                tmrQ3TimeLeft.Stop(); // Stop timer
                MessageBox.Show("Your time ran out!"); // Message to the user

                if (Global.currentQuestionNo >= MaxQuestions) // Checking if this is the last question
                {
                    CompleteQuiz(); // Initiate quiz completion sequence
                }
                else
                {
                    ShowNextQuestion(new frmQuizQ3()); // Else, show following question
                }
            }
        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            tmrQ3TimeLeft.Stop(); // Stop the timer to avoid running out of time with a correct answer
            btnSubmit.Enabled = false; // Disable the button so it connot be clicked again
            if (txtAnswer.Text.Equals(Question.correctAnswer, StringComparison.OrdinalIgnoreCase)) // If the text entered is the answer (ignoring case senstitivity)
            {
                txtAnswer.BackColor = Color.Green; // Colours of the text and textbox turn to green and white to show it is the correct answer
                txtAnswer.ForeColor = Color.White;
                Global.currentplayerScore++; // Current player score increases
                btnNext.Visible = true; // The quiz player is able to proceed to the next question
                picAnswer.Image = Properties.Resources.Correct; // Image feedback
                MessageBox.Show("Well done! This is the correct answer"); // Message feedback
            }
            else
            {
                picAnswer.Image = Properties.Resources.red; // Negative image feedback for incorrect answers
                btnNext.Visible = true;
                txtAnswer.BackColor = Color.Red; // Colours of the text box change to red and white
                txtAnswer.ForeColor = Color.White;

                MessageBox.Show("Incorrect. The answer is " + Question.correctAnswer); // Message feedback containing correction
            }
        }
    }
}
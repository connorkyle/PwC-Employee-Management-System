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

namespace PwC_forms
{
    public partial class frmLogin : Form
    {
        public int FailedAttempts = 0;

        public frmLogin()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*'; //Encrypt the password in the text box.
            
        }
        
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (FailedAttempts >= 5) // When the user fails to login 5 times, the program shuts down.
            {
                MessageBox.Show("Maximum number of failed login attempts surpassed. Shutting down.");
                Application.Exit();
            }
            else
            {
                if (txtUsername.Text == "Connor" && txtPassword.Text == "pass123") //Three valid admin usernames.
                {
                    MessageBox.Show("Login successful.");
                    this.Hide();
                    frmMainMenu MMenu = new frmMainMenu(); //If login is successful, open the main menu.
                    MMenu.Show();
                }
                else if (txtUsername.Text == "James" && txtPassword.Text == "pass123")
                {
                    MessageBox.Show("Login successful.");
                    this.Hide();
                    frmMainMenu MMenu = new frmMainMenu();
                    MMenu.Show();
                }
                else if (txtUsername.Text == "Ryan" && txtPassword.Text == "pass123")
                {
                    MessageBox.Show("Login successful.");
                    this.Hide();
                    frmMainMenu MMenu = new frmMainMenu();
                    MMenu.Show();
                }
                else
                {
                    FailedAttempts++; //Program keeping track of the number of failed attempts.
                    if (FailedAttempts >= 5) // When the user fails to login 5 times, the program shuts down.
                    {
                        MessageBox.Show("Maximum number of failed login attempts surpassed. Shutting down.");
                        Application.Exit();
                    }

                    else
                    {
                        MessageBox.Show("Login failed. Please try again.");
                    }
                }
            }
        }
    }
}

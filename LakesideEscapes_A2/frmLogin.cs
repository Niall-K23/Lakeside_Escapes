using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LakesideEscapes_A2
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.ToString();
            string password = txtPassword.Text.ToString();
            bool userMatch = false;

            //Presence check
            if (txtUsername.Text == "")
            {
                errProv1.SetError(txtUsername, "Please enter a value for the username.");
            }
            else if (txtPassword.Text == "")
            {
                errProv2.SetError(txtPassword, "Please enter a value for the password.");
            }
            else
            {
                errProv1.Clear();
                errProv2.Clear();



                //Find a match from the player list for the username and password
                for (int i = 0; i < LoginDetails.loginList.Count; i++)
                {
                    if (username == LoginDetails.loginList[i].username && password == LoginDetails.loginList[i].password)
                    {
                        userMatch = true;
                        break;
                    }
                }
                if (userMatch)
                {
                    Form mainMenu = new frmMainMenu();
                    this.Hide();
                    mainMenu.Show();
                }
                else
                {
                    MessageBox.Show("We have not found a match for the details, please retry.");
                }
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void btnReveal_MouseEnter(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';
        }

        private void btnReveal_MouseLeave(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }




    }
}


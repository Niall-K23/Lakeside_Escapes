using System;
using System.IO;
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
    public partial class frmSplash : Form
    {
        public frmSplash()
        {
            InitializeComponent();
        }

        private void frmSplash_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();

            tmrSplash.Start();
            pbLoading.ForeColor = Color.Red;
            Read();
        }

        //Progress bar will increase by 5
        private void tmrSplash_Tick(object sender, EventArgs e)
        {
            pbLoading.Increment(5);
            // label is optional
            lblTimer.Text = "Loading " + pbLoading.Value + "/100 %";
            //Opens next form, frmLogIn
            if (pbLoading.Value >= pbLoading.Maximum)
            {
                tmrSplash.Stop();
                Hide();
                Form nextForm = new frmLogin();
                nextForm.Show();
            }
        }

        private void Read()
        {
            StreamReader sr = new StreamReader("../../LoginDetails.txt");

            //Loop to read until the end of the textfile
            while (!sr.EndOfStream)
            {
                //Create object
                LoginDetails loginDetails = new LoginDetails();

                loginDetails.username = sr.ReadLine();
                loginDetails.password = sr.ReadLine();
            
                //Add player details to list
                LoginDetails.loginList.Add(loginDetails);
            }

            sr.Close();
        }
    }
}

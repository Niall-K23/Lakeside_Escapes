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
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void pctBooking_Click(object sender, EventArgs e)
        {
            pctBilling.Visible = false;
            pctBooking.Visible = false;
            pctStock.Visible = false;
            pctCourses.Visible = true;
            pctWorkshops.Visible = true;
            pctPods.Visible = true;
            pctBack.Visible = true;
        }

        private void pctBack_Click(object sender, EventArgs e)
        {
            pctBilling.Visible = true;
            pctBooking.Visible = true;
            pctStock.Visible = true;
            pctCourses.Visible = false;
            pctWorkshops.Visible = false;
            pctPods.Visible = false;
            pctBack.Visible = false;
        }

        private void pctBilling_MouseEnter(object sender, EventArgs e)
        {

        }

        private void pctStock_Click(object sender, EventArgs e)
        {
            frmStockMenu sMenu = new frmStockMenu();
            sMenu.Show();
            this.Hide();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}

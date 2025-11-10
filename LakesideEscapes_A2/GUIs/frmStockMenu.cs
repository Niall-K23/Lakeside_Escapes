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
    public partial class frmStockMenu : Form
    {
        public frmStockMenu()
        {
            InitializeComponent();
        }

        private void pctOrders_Click(object sender, EventArgs e)
        {
            frmOrder order = new frmOrder();
            this.Close();
            order.Show();
        }

        private void pctSupplier_Click(object sender, EventArgs e)
        {
            frmSupplier supplier = new frmSupplier();
            this.Close();
            supplier.Show();

        }

        private void pctStock_Click(object sender, EventArgs e)
        {
            frmStock stock = new frmStock();
            this.Close();
            stock.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form login = new frmLogin();
            this.Close();
            login.Show();
        }

        private void frmStockMenu_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Hide();
        }
    }
}

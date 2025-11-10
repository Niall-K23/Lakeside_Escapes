using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LakesideEscapes_A2
{
    public partial class frmOrder : Form
    {
        public frmOrder()
        {
            InitializeComponent();
        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();

            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT SupplierName FROM tblSupplier", connection))
                {
                    //Create a SqlDataAdapter to fill a DataTable
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            cmbSupplier.Items.Add(dataTable.Rows[i]["SupplierName"].ToString());
                        }
                    }
                }


            }

            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("SELECT ItemDescription FROM tblItem", connection))
                {
                    //Create a SqlDataAdapter to fill a DataTable
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        for (int i = 0; i < dataTable.Rows.Count; i++)
                        {
                            cmbItem.Items.Add(dataTable.Rows[i]["ItemDescription"].ToString());
                        }
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Count and display number of items ordered
            int numberOfItems = dgvOrder.Rows.Count;
            txtTotalItems.Text = numberOfItems.ToString();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            this.Close();
            login.Show();
        }

        private void btnAddNewOrder_Click(object sender, EventArgs e)
        {

        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockMenu stockMenu = new frmStockMenu();
            this.Close();
            stockMenu.Show();
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You are currently on the Order form");
        }

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStock stock = new frmStock();
            this.Close();
            stock.Show();
        }

        private void supplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSupplier supplier = new frmSupplier();
            this.Close();
            supplier.Show();
        }
    }
    
}

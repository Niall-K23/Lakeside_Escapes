using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LakesideEscapes_A2
{
    public partial class frmStock : Form
    {
        public frmStock()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockMenu stockMenu = new frmStockMenu();
            this.Close();
            stockMenu.Show();
        }

        private void frmStock_Load(object sender, EventArgs e)
        {
            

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

            try
            {
                //Establish a connection
                using (SqlConnection connection = dbConnections.dbConnect())
                {

                    connection.Open();

                    //Create a SqlCommand to select data from Item table
                    using (SqlCommand command = new SqlCommand("SELECT * FROM tblItem", connection))
                    {

                        //Create a SqlDataAdapter to fill a DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {

                            //Create a DataTable to hold the data
                            DataTable stockDataTable = new DataTable();

                            //Fill the DataTable with the data from the Supplier Table
                            adapter.Fill(stockDataTable);

                            //Bind the DataTable to the DataGridView
                            dgvStock.DataSource = stockDataTable;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to showcase data from table" + ex);
            }
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrder order = new frmOrder();
            this.Close();
            order.Show();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockMenu stockMenu = new frmStockMenu();
            this.Close();
            stockMenu.Show();
        }

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You are currently on the Stock form");
        }

        private void supplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSupplier supplier = new frmSupplier();
            this.Close();
            supplier.Show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbItem.SelectedValue != null)
            {
                try
                {
                    string itemDescription = Convert.ToString(cmbItem.SelectedValue);

                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();
                        // Use LIKE operator to search for supplier name
                        string query = "SELECT * FROM tblItem WHERE ItemDescription = @itemDescription AND (CurentStockLevel LIKE @Qty)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@itemDescription", itemDescription);
                        // Use '%' to match any characters before and after the supplied name
                        //command.Parameters.AddWithValue("@SupplierName", "%" + txtName.Text + "%");
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable stockDataTable = new DataTable();
                        adapter.Fill(stockDataTable);
                        dgvStock.DataSource = stockDataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error filtering: {ex.Message}");
                }
            }
        }
    }
}

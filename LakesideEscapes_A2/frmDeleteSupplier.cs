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
    public partial class frmDeleteSupplier : Form
    {
        public frmDeleteSupplier()
        {
            InitializeComponent();
        }

        private void frmDeleteSupplier_Load(object sender, EventArgs e)
        {
            try
            {

                //Establish a connection
                using (SqlConnection connection = dbConnections.dbConnect())
                {

                    connection.Open();

                    //Create a SqlCommand to select data from test table
                    using (SqlCommand command = new SqlCommand("SELECT * FROM tblSupplier", connection))
                    {

                        //Create a SqlDataAdapter to fill a DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {

                            //Create a DataTable to hold the data
                            DataTable orderDataTable = new DataTable();

                            //Fill the DataTable with the data from the Order Table
                            adapter.Fill(orderDataTable);

                            //Bind the DataTable to the DataGridView
                            dgvDeleteSupplier.DataSource = orderDataTable;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to showcase data from table");
            }
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Sql;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LakesideEscapes_A2
{
    public partial class frmTest : Form
    {
        public frmTest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
               
                //Establish a connection
                using (SqlConnection connection = dbConnections.dbConnect())
                {
                    
                    connection.Open();

                    //Create a SqlCommand to select data from test table
                    using (SqlCommand command = new SqlCommand("SELECT * FROM tblOrder", connection))
                    {
                      
                        //Create a SqlDataAdapter to fill a DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            
                            //Create a DataTable to hold the data
                            DataTable orderDataTable = new DataTable();
                            
                            //Fill the DataTable with the data from the Order Table
                            adapter.Fill(orderDataTable);
                           
                            //Bind the DataTable to the DataGridView
                            dataGridView1.DataSource = orderDataTable;
                           
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to showcase data from table");
            }


        }

        private void frmTest_Load(object sender, EventArgs e)
        {

        }
    }
}

    


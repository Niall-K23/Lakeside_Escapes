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
    public partial class frmSupplier : Form
    {
        public frmSupplier()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void frmEditSupplier_Load(object sender, EventArgs e)
        {

            // Clear items to keep the combo box empty initially
            cmbCategory.Items.Clear();

            try
            { 
                    // Establish a connection
                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();

                        // Populate first category dropdown list box
                        using (SqlCommand command = new SqlCommand("SELECT DISTINCT CategoryID FROM tblSupplier", connection))
                        {
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    cmbCategory.Items.Add(reader["CategoryID"].ToString());
                                }
                            }
                        }

                        // Populate second category dropdown list box
                        using (SqlCommand command = new SqlCommand("SELECT DISTINCT CategoryID FROM tblSupplier", connection))
                        {
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    cmbAddCategory.Items.Add(reader["CategoryID"].ToString());
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to populate categories: " + ex.Message);
                }

                try
                {
                    // Establish a connection
                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();
                        // get all suppliers from the supplier table
                        using (SqlCommand command = new SqlCommand("SELECT * FROM tblSupplier", connection))
                        {
                            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            {
                                DataTable supplierDataTable = new DataTable();
                                adapter.Fill(supplierDataTable);

                                // display suppliers in the DataGridView
                                dgvSupplier.DataSource = supplierDataTable;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to showcase data from table" + ex);
                }
            }
            

        private void cmbCategory_DropDown(object sender, EventArgs e)
        {
            // Connect to database
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                //get categories from the database
                using (SqlCommand command = new SqlCommand("SELECT CategoryId, CategoryType FROM tblCategory", connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        //Display category types in the combo box
                        cmbCategory.DisplayMember = "CategoryType";
                        cmbCategory.ValueMember = "CategoryId";
                        cmbCategory.DataSource = dataTable;
                    }
                }
            }
        }

        private void cmbAddCategory_DropDown(object sender, EventArgs e)
        {
            // Connect to database
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                //get categories from the database
                using (SqlCommand command = new SqlCommand("SELECT CategoryId, CategoryType FROM tblCategory", connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Display category types in the combo box
                        cmbAddCategory.DisplayMember = "CategoryType";
                        cmbAddCategory.ValueMember = "CategoryId";
                        cmbAddCategory.DataSource = dataTable;
                    }
                }
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Supplier supplier = new Supplier();

            // Display Errors if validation not met
            List<string> errors = supplier.DisplayErrorMessages();
            if (errors.Count > 0)
            {
                foreach (string error in errors)
                {
                    MessageBox.Show(error);
                }
                return; // Stop further processing if there are errors
            }

            try
            {
                using (SqlConnection connection = dbConnections.dbConnect())
                {
                    connection.Open();

                    
                    // Insert a new supplier into the supplier table along with the category ID
                    string query = "INSERT INTO tblSupplier(SupplierName, Address1, Address2, Postcode, Email, TelephoneNo) VALUES(@SupplierName, @Address1, @Address2, @Postcode, @Email, @TelephoneNo)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text);
                        command.Parameters.AddWithValue("@Address1", txtSupplierAddress1.Text);
                        command.Parameters.AddWithValue("@Address2", txtSupplierAddress2.Text);
                        command.Parameters.AddWithValue("@Postcode", txtSupplierPostcode.Text);
                        command.Parameters.AddWithValue("@Email", txtSupplierEmail.Text);
                        command.Parameters.AddWithValue("@TelephoneNo", txtSupplierTelephoneNo.Text);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            //show record added message
                            MessageBox.Show("Record added to table");

                            // Refresh DataGridView after adding the record
                            DataTable supplierDataTable = new DataTable();
                            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM tblSupplier", connection))
                            {
                                adapter.Fill(supplierDataTable);
                            }
                            dgvSupplier.DataSource = supplierDataTable;

                            // Clear textboxes after adding a supplier
                            txtSupplierName.Clear();
                            txtSupplierAddress1.Clear();
                            txtSupplierAddress2.Clear();
                            txtSupplierPostcode.Clear();
                            txtSupplierEmail.Clear();
                            txtSupplierTelephoneNo.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add record");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"SQL Error adding: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding: {ex.Message}");
            }
        }

    

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //Check if a category is selected
            if (cmbCategory.SelectedValue != null)
            {
                try
                {
                    int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);

                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();
                        // Use LIKE operator to search for supplier name
                        string query = "SELECT * FROM tblSupplier WHERE CategoryID = @CategoryId AND (SupplierName LIKE @SupplierName)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@CategoryId", categoryId);
                        // Use '%' to match any characters before and after the supplied name
                        command.Parameters.AddWithValue("@SupplierName", "%" + txtName.Text + "%");
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable supplierDataTable = new DataTable();
                        adapter.Fill(supplierDataTable);
                        dgvSupplier.DataSource = supplierDataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error filtering: {ex.Message}");
                }
            }
            else
            if (txtName.Text != null)
            {
                try
                {
                    string supplierName = txtName.Text;

                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();
                        // Use LIKE operator to search for supplier name
                        string query = "SELECT * FROM tblSupplier WHERE SupplierName LIKE @SupplierName";
                        SqlCommand command = new SqlCommand(query, connection);
                        // Use '%' to match any characters before and after the supplied name
                        command.Parameters.AddWithValue("@SupplierName", "%" + txtName.Text + "%");
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable supplierDataTable = new DataTable();
                        adapter.Fill(supplierDataTable);
                        dgvSupplier.DataSource = supplierDataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error filtering: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Please enter a name");
            }
        }

        private void btnShowSupplierDetails_Click(object sender, EventArgs e)
        {
            btnShowSupplierDetails.Visible = false;
            grpSupplierDetails.Visible = true;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

        private void stockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStock stock = new frmStock();
            stock.Show();
            this.Hide();
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOrder order = new frmOrder();
            order.Show();
            this.Hide();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockMenu stockMenu = new frmStockMenu();
            this.Hide();
            stockMenu.Show();
            
        }

        private void dgvSupplier_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSupplier.Rows.Count)
            {
                dgvSupplier.Rows[e.RowIndex].Selected = true;

                ShowRowInfo(e.RowIndex);
                cmbAddCategory.Enabled = false;
            }
        }

        private void ShowRowInfo(int rowIndex)
        {
            txtSupplierName.Text = dgvSupplier.Rows[rowIndex].Cells["SupplierName"].Value.ToString();
            txtSupplierAddress1.Text = dgvSupplier.Rows[rowIndex].Cells["Address1"].Value.ToString();
            txtSupplierAddress2.Text = dgvSupplier.Rows[rowIndex].Cells["Address2"].Value.ToString();
            txtSupplierPostcode.Text = dgvSupplier.Rows[rowIndex].Cells["Postcode"].Value.ToString();
            txtSupplierEmail.Text = dgvSupplier.Rows[rowIndex].Cells["Email"].Value.ToString();          
            txtSupplierTelephoneNo.Text = dgvSupplier.Rows[rowIndex].Cells["TelephoneNo"].Value.ToString();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.SelectedRows.Count > 0)
            {
                int rowIndex = dgvSupplier.SelectedRows[0].Index;
                // Update DataGridView
                dgvSupplier.Rows[rowIndex].Cells["SupplierName"].Value = txtSupplierName.Text;
                dgvSupplier.Rows[rowIndex].Cells["Address1"].Value = txtSupplierAddress1.Text;
                dgvSupplier.Rows[rowIndex].Cells["Address2"].Value = txtSupplierAddress2.Text;
                dgvSupplier.Rows[rowIndex].Cells["Postcode"].Value = txtSupplierPostcode.Text;
                dgvSupplier.Rows[rowIndex].Cells["Email"].Value = txtSupplierEmail.Text;
                dgvSupplier.Rows[rowIndex].Cells["TelephoneNo"].Value = txtSupplierTelephoneNo.Text;
                

                // Update Database Table
                UpdateDatabase(rowIndex);

                MessageBox.Show("Row updated successfully.");
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }
        }

        private void UpdateDatabase(int rowIndex)
        {
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();
                // Update an existing supplier in the supplier table based on the supplier id value
                string query = "UPDATE tblSupplier SET SupplierName = @SupplierName, Address1 = @Address1, Address2 = @Address2, Postcode = @Postcode, Email = @Email, TelephoneNo = @TelephoneNo WHERE SupplierId = @SupplierId";
               
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text);
                    command.Parameters.AddWithValue("@Address1", txtSupplierAddress1.Text);
                    command.Parameters.AddWithValue("@Address2", txtSupplierAddress2.Text);
                    command.Parameters.AddWithValue("@Postcode", txtSupplierPostcode.Text);
                    command.Parameters.AddWithValue("@Email", txtSupplierEmail.Text);
                    command.Parameters.AddWithValue("@TelephoneNo", txtSupplierTelephoneNo.Text);
                   
                    // Assuming SupplierId is the primary key of tblSupplier
                    command.Parameters.AddWithValue("@SupplierId", dgvSupplier.Rows[rowIndex].Cells["SupplierId"].Value);

                    command.ExecuteNonQuery(); // Execute the command
                }

                cmbAddCategory.Enabled = true;
            }
        }
        private void btnSupplierDetails_Click(object sender, EventArgs e)
        {
            grpSupplierDetails.Visible = true;
            btnSupplierDetails.Visible = false;
        }

        private void supplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You are currently on the Supplier form");
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtName.Clear();
           
            // Establish a connection
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();
                // get all suppliers from the supplier table
                using (SqlCommand command = new SqlCommand("SELECT * FROM tblSupplier", connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable supplierDataTable = new DataTable();
                        adapter.Fill(supplierDataTable);

                        // display suppliers in the DataGridView
                        dgvSupplier.DataSource = supplierDataTable;
                    }
                }
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSupplierName.Clear();
            txtSupplierAddress1.Clear();
            txtSupplierAddress2.Clear();
            txtSupplierPostcode.Clear();
            txtSupplierTelephoneNo.Clear();
        }
    }
}



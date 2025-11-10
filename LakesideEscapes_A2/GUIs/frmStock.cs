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

      


        private void frmStock_Load(object sender, EventArgs e)
        {
            try
            {
                //Establish a connection
                using (SqlConnection connection = dbConnections.dbConnect())
                {
                    connection.Open();

                    // Load  data into controls on form
                    LoadStockData(connection);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to list Item information from database");
            }
        }
        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear previous values in the value filter box
            cmbValue.Items.Clear();

            try
            {
                //Establish a connection
                using (SqlConnection connection = dbConnections.dbConnect())
                {
                    connection.Open();

                    if (cmbFilter.Text == "Category")
                    {
                        LoadCategoryIDs(connection);
                    }
                    else if(cmbFilter.Text == "Item Name")
                    {
                        LoadItemNames(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadStockData(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("SELECT * FROM tblItem", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable stockDataTable = new DataTable();
                adapter.Fill(stockDataTable);
                dgvStock.DataSource = stockDataTable;
            }
        }

        private void LoadCategoryIDs(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand("SELECT CategoryID FROM tblCategory", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))

            {
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                //loop to get all categoryids from each row in the table
                foreach (DataRow row in dataTable.Rows)
                {
                    cmbValue.Items.Add(row["CategoryID"].ToString());
                }
            }
        }

        private void LoadItemNames(SqlConnection connection)
        {
            List<string> addedItemNames = new List<string>(); // List to keep track of added item names

            using (SqlCommand command = new SqlCommand("SELECT ItemName FROM tblItem", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Loop through each row in the table
                foreach (DataRow row in dataTable.Rows)
                {
                    string itemName = row["ItemName"].ToString();

                    // Check if the item name has not already been added
                    if (!addedItemNames.Contains(itemName))
                    {
                        cmbValue.Items.Add(itemName); // Add item name to value combobox
                        addedItemNames.Add(itemName); // Add item name to the list
                    }
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //check filter values have been selected
            if (!string.IsNullOrEmpty(cmbValue.Text))
            {
                try
                {
                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();

                        string query = "SELECT * FROM tblItem WHERE ";

                        if (cmbFilter.Text == "Item Name")
                        {
                            //add to query string
                            query += "ItemName = @itemName ";
                        }
                        else if (cmbFilter.Text == "Category")
                        {
                            // add to query string
                            query += "CategoryID = @categoryID ";
                        }

                        SqlCommand command = new SqlCommand(query, connection);

                        //show results for item description selected
                        if (cmbFilter.Text == "Item Name")
                            command.Parameters.AddWithValue("@itemName", cmbValue.Text);

                        if (cmbFilter.Text == "Category")
                            command.Parameters.AddWithValue("@categoryID", cmbValue.Text);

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

        private void btnSave_Click(object sender, EventArgs e)
        {

            Item newItem = new Item();
            newItem.ItemName = txtItemName.Text;
            newItem.ItemDescription = txtItemDescription.Text;
            newItem.UnitCost = Convert.ToDouble(txtUnitCost.Text);
            newItem.ReorderLevel = Convert.ToInt32(txtReorderLevel.Text);
            newItem.CurrentStockLevel = Convert.ToInt32(txtCurrentStock.Text);

            //    // Create a new item with values from textboxes
            //Item currentItem = new Item(
            //        txtItemName.Text,
            //        txtItemDescription.Text,
            //        Convert.ToDouble(txtUnitCost.Text),
            //        Convert.ToInt32(txtReorderLevel.Text),
            //        Convert.ToInt32(txtCurrentStock.Text)
            //    );

            // save item to database
            SaveItem(newItem);
            
        }
        private void SaveItem(Item item)
        {
            // Ask the user if they are sure they want to add the new item
            DialogResult result = MessageBox.Show("Are you sure you want to add the new item?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Proceed with adding the item to the database
                try
                {
                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();

                        string query = "INSERT INTO tblItem (CategoryID,ItemName, ItemDescription, UnitCost, ReorderLevel, CurrentStockLevel) " +
                                      "VALUES (@CategoryID, @ItemName, @ItemDescription, @UnitCost, @ReorderLevel, @CurrentStockLevel)";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@CategoryID", cmbCategoryID.Text);
                            command.Parameters.AddWithValue("@ItemName", item.ItemName);
                            command.Parameters.AddWithValue("@ItemDescription", item.ItemDescription);
                            command.Parameters.AddWithValue("@UnitCost", item.UnitCost);
                            command.Parameters.AddWithValue("@ReorderLevel", item.ReorderLevel);
                            command.Parameters.AddWithValue("@CurrentStockLevel", item.CurrentStockLevel);
                            command.ExecuteNonQuery();

                            //Refreshing Data Grid View with new updated data
                            DataTable stockDataTable = new DataTable();
                            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM tblItem", connection))
                            {
                                adapter.Fill(stockDataTable);
                            }
                            dgvStock.DataSource = stockDataTable;
                        }
                    }

                    //clear data entry
                    ClearData();
                }
                catch (Exception ex)
                {
                    //show error to the user
                    MessageBox.Show("Error adding item to the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            //user doesn't want to proceed - return to form
            else if (result == DialogResult.No)
            {
                // Ask the user if they want to clear the textboxes
                DialogResult clearResult = MessageBox.Show("Do you want to clear the textboxes?", "Clear Textboxes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (clearResult == DialogResult.Yes)
                {
                    ClearData();
                }
            }
        }

        private void ClearData()
        {
            // Clear all textboxes
            txtItemName.Clear();
            cmbCategoryID.SelectedIndex = -1;
            cmbCategoryID.Enabled = true;
            txtItemDescription.Clear();
            txtUnitCost.Clear();
            txtReorderLevel.Clear();
            txtCurrentStock.Clear();
        }

        private void ResetTextBoxColors()
        {
            txtItemName.ForeColor = SystemColors.Window;
            txtItemDescription.ForeColor = SystemColors.Window;
            txtUnitCost.ForeColor = SystemColors.Window;
            txtReorderLevel.ForeColor = SystemColors.Window;
            txtCurrentStock.ForeColor = SystemColors.Window;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }


        //***MENU ITEMS***//
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockMenu stockMenu = new frmStockMenu();
            this.Close();
            stockMenu.Show();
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

        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvStock.Rows.Count)
            {
                dgvStock.Rows[e.RowIndex].Selected = true;

                ShowRowInfo(e.RowIndex);
            }
        }

        private void ShowRowInfo(int rowIndex)
        {
            txtItemName.Text = dgvStock.Rows[rowIndex].Cells["ItemName"].Value.ToString();
            txtItemDescription.Text = dgvStock.Rows[rowIndex].Cells["ItemDescription"].Value.ToString();
            txtUnitCost.Text = dgvStock.Rows[rowIndex].Cells["UnitCost"].Value.ToString();
            txtReorderLevel.Text = dgvStock.Rows[rowIndex].Cells["ReorderLevel"].Value.ToString();
            txtCurrentStock.Text = dgvStock.Rows[rowIndex].Cells["CurrentStockLevel"].Value.ToString();
           
            cmbCategoryID.Enabled = false;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count > 0)
            {
                int rowIndex = dgvStock.SelectedRows[0].Index;

                if (StockItemChanges(rowIndex))
                {
                    DialogResult result = MessageBox.Show("Changes have been made. Do you want to update the row?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Update DataGridView
                        dgvStock.Rows[rowIndex].Cells["ItemName"].Value = txtItemName.Text;
                        dgvStock.Rows[rowIndex].Cells["ItemDescription"].Value = txtItemDescription.Text;
                        dgvStock.Rows[rowIndex].Cells["UnitCost"].Value = txtUnitCost.Text;
                        dgvStock.Rows[rowIndex].Cells["ReorderLevel"].Value = txtReorderLevel.Text;
                        dgvStock.Rows[rowIndex].Cells["CurrentStockLevel"].Value = txtCurrentStock.Text;

                        // Update Database Table
                        UpdateDatabase(rowIndex);

                        MessageBox.Show("Row updated successfully.");
                    }
                }
                else
                {
                    MessageBox.Show("No changes detected.");

                }
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }
        }
        private bool StockItemChanges(int rowIndex)
        {
            bool changesDetected = false;

            if (txtItemName.Text != dgvStock.Rows[rowIndex].Cells["ItemName"].Value.ToString() ||
                txtItemDescription.Text != dgvStock.Rows[rowIndex].Cells["ItemDescription"].Value.ToString() ||
                txtUnitCost.Text != dgvStock.Rows[rowIndex].Cells["UnitCost"].Value.ToString() ||
                txtReorderLevel.Text != dgvStock.Rows[rowIndex].Cells["ReorderLevel"].Value.ToString() ||
                txtCurrentStock.Text != dgvStock.Rows[rowIndex].Cells["CurrentStockLevel"].Value.ToString())
            {
                changesDetected = true;
            }

            return changesDetected;
        }
        private void UpdateDatabase(int rowIndex)
        {
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();
                // Update an existing supplier in the supplier table based on the supplier id value
                string query = "UPDATE tblItem SET ItemName = @ItemName, ItemDescription = @ItemDescription, UnitCost = @UnitCost, " +
                    "ReorderLevel = @ReorderLevel, CurrentStockLevel = @CurrentStockLevel  WHERE ItemID = @ItemID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", txtItemName.Text);
                    command.Parameters.AddWithValue("@ItemDescription", txtItemDescription.Text);
                    command.Parameters.AddWithValue("@UnitCost", txtUnitCost.Text);
                    command.Parameters.AddWithValue("@ReorderLevel", txtReorderLevel.Text);
                    command.Parameters.AddWithValue("@CurrentStockLevel", txtCurrentStock.Text);


                    command.Parameters.AddWithValue("@ItemID", dgvStock.Rows[rowIndex].Cells["ItemID"].Value);

                    command.ExecuteNonQuery(); // Execute the command
                }
            }
        }
    }     
}

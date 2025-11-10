using System;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Printing;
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
            CenterToScreen();
        }

        private OrderDetails orderDetails = new OrderDetails();

        private void frmOrder_Load(object sender, EventArgs e)
        {
            LoadNextOrderId();
            PopulateSupplierComboBox();
            CheckReorderItems();

        }
        private void LoadNextOrderId()
        {
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                string query = "SELECT TOP 1 OrderID FROM tblOrder ORDER BY OrderID DESC";
               
                SqlCommand commandOrderID = new SqlCommand(query, connection);
               
                object lastOrderIdResult = commandOrderID.ExecuteScalar();
                int nextOrderId = 1;
               
                if (lastOrderIdResult != null && !DBNull.Value.Equals(lastOrderIdResult))
                {
                    int lastOrderId = Convert.ToInt32(lastOrderIdResult);
                    nextOrderId = lastOrderId + 1;
                }
                txtOrderID.Text = nextOrderId.ToString();
                txtOrderDate.Text = DateTime.Now.ToShortDateString();
                connection.Close();
            }
        }
        private void PopulateSupplierComboBox()
        {
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                string supplierQuery = "SELECT SupplierID, SupplierName FROM tblSupplier";

                SqlCommand commandSupplier = new SqlCommand(supplierQuery, connection);
                SqlDataReader reader = commandSupplier.ExecuteReader();
                cmbSupplier.Items.Clear();

                while(reader.Read())
{
                    // get SupplierID and SupplierName from the database
                    int supplierID = reader.GetInt16(0); 
                    string supplierName = reader.GetString(1);

                    // Create a Supplier object to store the ID and Name
                    Supplier supplier = new Supplier(supplierID, supplierName); // Create Supplier object

                    // Add the Supplier object to ComboBox items
                    cmbSupplier.Items.Add(supplier); // Add Supplier object instead of string representation
                }

                reader.Close();
                connection.Close();
            }

        }
        private void CheckReorderItems()
        {
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();
                
                string reorderQuery = "SELECT * FROM tblItem WHERE CurrentStockLevel < ReorderLevel";
                SqlCommand commandReorder = new SqlCommand(reorderQuery, connection);
                using (SqlDataReader reader = commandReorder.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        lblReorder.Visible = true;
                        btnReorder.Visible = true;
                    }
                }
                connection.Close();
            }
        }
        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Use the supplierID to filter the item names associated with the selected supplier
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                // First, clear out any existing items in the cmbItemName combo box
                cmbItemName.Items.Clear();

                // Check if something was actually selected in the cmbSupplier combo box
                if (cmbSupplier.SelectedItem != null && cmbSupplier.SelectedItem is Supplier selectedSupplier)
                {
                    int supplierID = selectedSupplier.SupplierID;

                    string getCategoryIDQuery = "SELECT CategoryID FROM tblSupplier WHERE SupplierID = @SupplierID";

                    using (SqlCommand getCategoryIDCommand = new SqlCommand(getCategoryIDQuery, connection))
                    {
                        getCategoryIDCommand.Parameters.AddWithValue("@SupplierID", supplierID);

                        try
                        {
                            // Execute scalar to get the CategoryID
                            object categoryIDResult = getCategoryIDCommand.ExecuteScalar();

                            if (categoryIDResult != null)
                            {
                                int categoryID = Convert.ToInt32(categoryIDResult);

                                string query = @"SELECT DISTINCT i.ItemName 
                                 FROM tblItem i 
                                 JOIN tblSupplier s ON i.CategoryID = s.CategoryID 
                                 WHERE s.CategoryID = @CategoryID";

                                using (SqlCommand commandItem = new SqlCommand(query, connection))
                                {
                                    commandItem.Parameters.AddWithValue("@CategoryID", categoryID);

                                    using (SqlDataReader reader = commandItem.ExecuteReader())
                                    {
                                        while (reader.Read())
                                        {
                                            cmbItemName.Items.Add(reader["ItemName"].ToString());
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // Handle case where CategoryID is null
                                Console.WriteLine("CategoryID is null for the selected supplier.");
                            }
                        }
                        catch (Exception ex)
                        {
                            // Handle any exceptions
                            Console.WriteLine("Error retrieving CategoryID: " + ex.Message);
                        }
                    }
                }

            }
        }

        private void cmbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear previous items in the item description combo box
            cmbItemDescription.Items.Clear();

            // Check if an item is selected
            if (cmbItemName.SelectedItem != null)
            {
                // Get the selected item name
                string selectedItemName = cmbItemName.SelectedItem.ToString();

                // Query the database for the item description based on the selected item name
                using (SqlConnection connection = dbConnections.dbConnect())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("SELECT ItemDescription FROM tblItem WHERE ItemName = @ItemName", connection))
                    {
                        command.Parameters.AddWithValue("@ItemName", selectedItemName);
                        //Create a SqlDataReader to read the data
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Populate item descriptions in the combo box
                            while (reader.Read())
                            {
                                cmbItemDescription.Items.Add(reader["ItemDescription"].ToString());
                            }
                        }
                    }
                }
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            cmbSupplier.Enabled = false;
            // Validate order details             
            orderDetails.OrderDate = Convert.ToDateTime(txtOrderDate.Text);
            orderDetails.Supplier = cmbSupplier.Text;
            orderDetails.ItemName = cmbItemName.Text;
            orderDetails.ItemDescription = cmbItemDescription.Text;
            if(txtQuantity.Text == "")
            {
                MessageBox.Show("Enter a value for quantity"); 
                
            }
            else
            {
                orderDetails.Quantity = Convert.ToInt32(txtQuantity.Text);
            }
            if (orderDetails.errorMessages.Count > 0)
            {
                orderDetails.ValidationErrorsOrderDetails();
            }
            else 
            { 
                orderDetails.Quantity = Convert.ToInt32(txtQuantity.Text);
                // Check if columns are already added
                if (dgvOrder.Columns.Count == 0)
                {
                    // Add columns
                    dgvOrder.Columns.Add("ItemName", "Item Name");
                    dgvOrder.Columns.Add("ItemDescription", "Item Description");
                    dgvOrder.Columns.Add("Quantity", "Quantity");
                }

                // Add selected items to DataGridView
                if (cmbItemName.SelectedItem != null && cmbItemDescription.SelectedItem != null)
                {
                    dgvOrder.Rows.Add(
                    cmbItemName.SelectedItem?.ToString(),
                    cmbItemDescription.SelectedItem?.ToString(),
                    txtQuantity.Text
                );

                    // Clear combo boxes and quantity textbox
                    cmbItemName.SelectedIndex = -1;
                    cmbItemDescription.SelectedIndex = -1;
                    txtQuantity.Text = "";

                    // Update total items ordered with coutn of rows from datagrid view
                    UpdateTotalItemsOrdered();
                }
                else
                {
                    MessageBox.Show("Please select an item and its description.");
                }
            }
        }

        private void UpdateTotalItemsOrdered()
        {
            int count = 0;

            // Iterate through rows and count non-null rows
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    count++;
                }
            }

            // Update total items ordered textbox
            txtTotalItems.Text = count.ToString();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvOrder.Rows.Count == 0) // Check if there are no rows in the DataGridView
                {
                    MessageBox.Show("Please add items to the order.", "No Items", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return; // Exit the method if there are no items
                }

                // Get the supplier and date
                int supplierID = ((Supplier)cmbSupplier.SelectedItem).SupplierID;
                    DateTime orderDate = Convert.ToDateTime(txtOrderDate.Text);

                    // Connect to the database
                    using (SqlConnection connection = dbConnections.dbConnect())
                    {
                        connection.Open();

                        // Insert into tblOrder
                        string insertOrderQuery = "INSERT INTO tblOrder (OrderDate, SupplierID) VALUES (@OrderDate, @SupplierID); SELECT SCOPE_IDENTITY();";
                        SqlCommand insertOrderCommand = new SqlCommand(insertOrderQuery, connection);
                        insertOrderCommand.Parameters.AddWithValue("@OrderDate", orderDate);
                        insertOrderCommand.Parameters.AddWithValue("@SupplierID", supplierID);
                        int orderId = Convert.ToInt32(insertOrderCommand.ExecuteScalar());

                        // Insert into tblOrderItem for each item in the data grid view
                        foreach (DataGridViewRow row in dgvOrder.Rows)
                        {
                            // Check if the row is not null
                            if (!row.IsNewRow)
                            {
                                string itemName = row.Cells["ItemName"].Value.ToString();
                                string itemDescription = row.Cells["ItemDescription"].Value.ToString();
                                int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

                                // Query to get ItemID based on ItemName and ItemDescription
                                string getItemIdQuery = "SELECT ItemID FROM tblItem WHERE ItemName = @ItemName AND ItemDescription = @ItemDescription";
                                SqlCommand getItemIdCommand = new SqlCommand(getItemIdQuery, connection);
                                getItemIdCommand.Parameters.AddWithValue("@ItemName", itemName);
                                getItemIdCommand.Parameters.AddWithValue("@ItemDescription", itemDescription);
                                int itemId = Convert.ToInt32(getItemIdCommand.ExecuteScalar());


                                string insertOrderItemQuery = "INSERT INTO tblOrderItem (OrderID, ItemID, Quantity) VALUES (@OrderID, @ItemID, @Quantity);";
                                SqlCommand insertOrderItemCommand = new SqlCommand(insertOrderItemQuery, connection);
                                insertOrderItemCommand.Parameters.AddWithValue("@OrderID", orderId);
                                insertOrderItemCommand.Parameters.AddWithValue("@ItemID", itemId);
                                insertOrderItemCommand.Parameters.AddWithValue("@Quantity", quantity);
                                insertOrderItemCommand.ExecuteNonQuery();
                            }
                        }

                        // Show dialog after placing the order
                        DialogResult result = MessageBox.Show("Order placed successfully! Do you want to print the order?", "Print Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            PrintOrder();
                        }

                        // reset order form
                        ResetOrderForm();
                    }
                      
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred placing the order: " + ex.Message);
            }
        }

        private void PrintOrder()
        {
            // Create a PrintDocument object
            PrintDocument pd = new PrintDocument();

            // Add PrintPage event handler
            pd.PrintPage += new PrintPageEventHandler(pd_PrintPage);

            // Print the document
            pd.Print();
        }
        private void pd_PrintPage(object sender, PrintPageEventArgs ev)
        {
            // Set font and brush for drawing text
            Font printFont = new Font("Bodoni MT", 12);
            SolidBrush brush = new SolidBrush(Color.Black);

            // Initialize a StringFormat object
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Near;

            // Get order details from the form
            string orderID = txtOrderID.Text;
            string orderDate = txtOrderDate.Text;
            string supplierID = ((Supplier)cmbSupplier.SelectedItem).SupplierID.ToString();
            string supplierName = ((Supplier)cmbSupplier.SelectedItem).SupplierName;
            string totalItemsOrdered = txtTotalItems.Text;

            // Draw order details
            ev.Graphics.DrawString("Order ID: " + orderID, printFont, brush, 50, 50);
            ev.Graphics.DrawString("Order Date: " + orderDate, printFont, brush, 50, 70);
            ev.Graphics.DrawString("Supplier ID: " + supplierID, printFont, brush, 50, 90);
            ev.Graphics.DrawString("Supplier Name: " + supplierName, printFont, brush, 50, 110);

            // Draw a line 
            int lineY = 130; 
            ev.Graphics.DrawLine(new Pen(Color.Black), 50, lineY, ev.PageBounds.Width - 50, lineY);

            // Draw items ordered
            int startY = 150;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (!row.IsNewRow)
                {
                    string itemName = row.Cells["ItemName"].Value.ToString();
                    string itemDescription = row.Cells["ItemDescription"].Value.ToString();
                    string quantity = row.Cells["Quantity"].Value.ToString();
                    string itemLine = itemName + " - " + itemDescription + " (Qty: " + quantity + ")";
                    ev.Graphics.DrawString(itemLine, printFont, brush, 50, startY);
                    startY += 20; // Move to the next line
                }
            }

            // Draw total items ordered
            startY += 20;
            ev.Graphics.DrawString("Total Items Ordered: " + totalItemsOrdered, printFont, brush, 50, startY);

            // Draw footer
            int footerY = ev.PageBounds.Height - 50;
            ev.Graphics.DrawString("Lakeside Escapes", printFont, brush, 50, footerY);
        }


    

    private void ResetOrderForm()
        {
            using (SqlConnection connection = dbConnections.dbConnect())
            {
                connection.Open();

                // Query - get last orderid from tblORder
                string query = "SELECT TOP 1 OrderID FROM tblOrder ORDER BY OrderID DESC";
                SqlCommand commandOrderID = new SqlCommand(query, connection);
                object lastOrderIdResult = commandOrderID.ExecuteScalar();
                int nextOrderId = 1; // Default value if no orders exist
                if (lastOrderIdResult != null && !DBNull.Value.Equals(lastOrderIdResult))
                {
                    int lastOrderId = Convert.ToInt32(lastOrderIdResult);
                    nextOrderId = lastOrderId + 1;
                }

                // Reset textboxes
                txtOrderID.Text = nextOrderId.ToString(); // Set the next order ID
                txtOrderDate.Text = DateTime.Today.ToString("yyyy-MM-dd"); // Set current date

                txtQuantity.Text = "";
                txtTotalItems.Text = "";

                // Clear comboboxes
                cmbSupplier.SelectedIndex = -1;
                cmbItemName.Items.Clear();
                cmbItemDescription.Items.Clear();

                // Clear DataGridView
                dgvOrder.Rows.Clear();

                cmbSupplier.Enabled = true;
            }
        }


        //***MENU ITEMS***//
        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStockMenu stockMenu = new frmStockMenu();
            this.Close();
            stockMenu.Show();
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            this.Close();
            login.Show();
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

        private void btnReorder_Click(object sender, EventArgs e)
        {
            frmReorder reorder = new frmReorder();
            reorder.Show();
            this.Hide();
        }


    }
    
}

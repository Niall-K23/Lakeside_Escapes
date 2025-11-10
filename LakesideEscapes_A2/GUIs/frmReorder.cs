using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Sql;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LakesideEscapes_A2
{
    public partial class frmReorder : Form
    {
        public frmReorder()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void frmReorder_Load(object sender, EventArgs e)
        {
            try
            {
                //Establish a connection and fill datagrid view with items
                using (SqlConnection connection = dbConnections.dbConnect())
                {
                    connection.Open();

                    string query = "SELECT * FROM tblItem WHERE CurrentStockLevel < ReorderLevel";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable stockDataTable = new DataTable();
                    adapter.Fill(stockDataTable);
                    dgvReorder.DataSource = stockDataTable;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Unable to connect to database" + ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmOrder order = new frmOrder();
            order.Show();
            this.Hide();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReorder.Rows.Count > 0)
            {
                // Confirmation to print
                DialogResult result = MessageBox.Show("Are you sure you wish to print?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    MessageBox.Show("Printing Reorder Items List");

                    PrintDialog printDialog = new PrintDialog();
                    if (printDialog.ShowDialog() == DialogResult.OK)
                    {
                        PrintDocument printDocument = new PrintDocument();
                        printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument_PrintPage);

                        // Associate PrintDocument with PrintDialog
                        printDialog.Document = printDocument;

                        // Print
                        printDocument.Print();
                    }
                }
            }
            else
            {
                // No items to print
                MessageBox.Show("No items to print.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void printDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            PrintDocument printDocument = new PrintDocument();

            // Set page layout to Landscape
            printDocument.DefaultPageSettings.Landscape = true;

            // Drawing DataGridView content on PrintDocument
            DataGridViewPrint(dgvReorder, e);

            // Insert custom footer
            string footerText = $"Lakeside Escapes - Reorder List";
            Font footerFont = new Font("Bodoni MT", 10, FontStyle.Regular, GraphicsUnit.Point);
            Brush footerBrush = Brushes.Black;
            float footerHeight = e.Graphics.MeasureString(footerText, footerFont).Height;
            e.Graphics.DrawString(footerText, footerFont, footerBrush, e.MarginBounds.Left, e.MarginBounds.Bottom + footerHeight);
        }

        private void DataGridViewPrint(DataGridView dataGridView, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Define the starting position
            int xPos = 50;
            int yPos = (int)e.MarginBounds.Top;

            // Define the row height and cell width
            int rowHeight = dataGridView.RowTemplate.Height;
            int cellWidth = 100;

            // Define the font
            Font font = dataGridView.Font;

            // Draw header
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                e.Graphics.DrawString(column.HeaderText, font, Brushes.Black, new Rectangle(xPos, yPos, cellWidth, rowHeight));
                xPos += cellWidth;
            }
            yPos += rowHeight;

            // Draw data
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                xPos = 50;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null) // Check if cell value is not null
                    {
                        e.Graphics.DrawString(cell.Value.ToString(), font, Brushes.Black, new Rectangle(xPos, yPos, cellWidth, rowHeight));
                    }
                    xPos += cellWidth;
                }
                yPos += rowHeight;

                // Check if there's enough space left for another row
                if (yPos + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                }

            }
        }
    }
}

    


using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;

namespace LakesideEscapes_A2
{
     class OrderDetails
    {
        private DateTime orderDate;
        private string supplier;
        private string itemName;
        private string itemDescription;
        private int quantity;


        //List of string values to hold validation error messages
        public List<string> errorMessages = new List<string>();

        public DateTime OrderDate
        {
            get {  return orderDate; }
            set
            {
                //set to current date for order
                value = DateTime.Now;
                orderDate = value;
            }
        }
        public string Supplier {
            get { return supplier; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    supplier = value;
                    errorMessages.Remove("Please select a supplier.");
                }
                else
                {
                    errorMessages.Add("Please select a supplier.");
                }
            }
        }
        public string ItemName
        {
            get { return itemName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    itemName = value;
                    errorMessages.Remove("Please select an Item Name.");
                }
                else
                {
                    errorMessages.Add("Please select an Item name.");
                }
            }
        }
        public string ItemDescription
        {
            get { return itemDescription; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    itemDescription = value;
                    errorMessages.Remove("Please choose the item description.");
                }
                else
                {
                    errorMessages.Add("Please choose the item description.");
                }
            }
        }
        public int Quantity
        {
            get { return quantity; }
            set
            {
                //QuantityOrdered must be greater than 0
                if (value > 0)
                {
                    quantity = value;
                    errorMessages.Remove("Your quantity ordered must be greater than 0.");
                }
                else
                {
                    errorMessages.Add("Your quantity ordered must be greater than 0.");
                }
            }
        }
       
        public void ValidationErrorsOrderDetails()
        {
            // Display validation errors
            MessageBox.Show(string.Join("\n",errorMessages), "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        

    }
}

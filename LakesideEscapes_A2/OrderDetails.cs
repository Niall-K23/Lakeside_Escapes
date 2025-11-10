using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakesideEscapes_A2
{
     class OrderDetails
    {
        private DateTime orderDate;
        private string supplier;
        private string item;
        private int quantityOrdered;
        private double unitCost;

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
                }
                else
                {
                    errorMessages.Add("Please do not leave the Supplier Name field blank.");
                }
            }
        }
        public string Item
        {
            get { return item; }
            set
            {

                if (!string.IsNullOrEmpty(value))
                {
                    item = value;
                }
                else
                {
                    errorMessages.Add("Please do not leave the Item field blank.");
                }
            }
        }
        public int QuantityOrdered
        {
            get { return quantityOrdered; }
            set
            {
                //QuantityOrdered must be greater than 0
                if (value > 0)
                {
                    quantityOrdered = value;
                }
                else
                {
                    quantityOrdered = 0;
                    errorMessages.Add("Your quantity ordered must be greater than 0.");
                }
            }
        }
        public double UnitCost
        {
            get
            { return unitCost; }
            set
            {// UnitCost must be greater than 0
                if (value > 0)
                {
                    unitCost = value;
                }
                else
                {
                    unitCost = 0.00;
                    errorMessages.Add("Your Unit Cost must be greater than 0.");
                }
            }
        }

    }
}

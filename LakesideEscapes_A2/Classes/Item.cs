using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakesideEscapes_A2
{
    class Item
    {
        private int itemID;
        private string itemName;
        private string itemDescription;
        private double? unitCost;
        private int? reorderLevel;
        private int? currentStockLevel;

        private List<string> errorMessages = new List<string>();

        //deafult constructor
        public Item()
        {          
            itemName = "";
            itemDescription = "";
            unitCost = 0.0;
            reorderLevel = 0;
            currentStockLevel = 0;
        }
        public Item(string itemName, string itemDescription, double unitCost, int reorderLevel, int currentStockLevel)
        {
            ItemName = itemName;
            ItemDescription = itemDescription;
            UnitCost = unitCost;
            ReorderLevel = reorderLevel;
            CurrentStockLevel = currentStockLevel;
        }


        public int ItemID
        {
            get { return itemID; }
            private set { itemID = value; }
        }

        public string ItemName
        {
            get { return itemName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Item Name cannot be left blank.");
                }
                else
                {
                    itemName = value;
                }
                
            }
        }
        public string ItemDescription
        {
        
            get { return itemDescription; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Item Name cannot be left blank.");
                }
                else
                {
                    itemDescription = value;
                }
                
            }
        }



        public double? UnitCost
        {
            get { return unitCost; }
            set
            {
                if (value == null)
                {
                        // Add validation message to the error messages list
                        errorMessages.Add("Unit cost cannot be left blank.");
                    }
                    else
                    {
                        unitCost = value;
                    }
               
            }
        }

        public int? ReorderLevel
        {
            get { return reorderLevel; }
            set
            {
                if (value == null)
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Unit cost cannot be left blank.");
                }
                else
                {
                    reorderLevel = value;
                }
            }
        }

        public int? CurrentStockLevel
        {
            get { return currentStockLevel; }
            set
            {


                if (value ==null)
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Unit cost cannot be left blank.");
                }
                else
                {
                    reorderLevel = value.Value; // Access the actual value if it's not null
                }
            }
        }

        // Method to show error messages
        public List<string> DisplayErrorMessages()
        {
            return errorMessages;
        }


    }
}

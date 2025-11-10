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
        private string itemDescription;
        private double unitCost;

        //List of string values to hold validation error messages
        public List<string> errorMessages = new List<string>();

        public int ItemID
        {
            get { return itemID; }
            set { itemID = value; }
        }

        public string ItemDescription
        {
            get { return itemDescription; }
            set 
            {
                //Presence check
                if (string.IsNullOrEmpty(value))
                {
                    errorMessages.Add("Please do not leave the Name field blank.");
                }
                //Digit check
                try
                {
                    for (int i = 0; i < value.Length; i++)
                    {
                        if (!char.IsLetter(value[i]))
                        {
                            throw new Exception("You cannot enter numeric values into the name textbox, please reenter.");
                        }
                    }
                }
                catch (Exception errorN)
                {
                    errorMessages.Add(errorN.Message);
                }

                itemDescription = value; 
            }
        }

        public double UnitCost
        {
            get { return unitCost; }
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

using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakesideEscapes_A2
{
    class Supplier
    {
        private int supplierID;
        private string supplierName, supplierAddress1, supplierAddress2, supplierPostcode, supplierEmail, supplierTeleNo;

        private List<string> errorMessages = new List<string>();

        public Supplier()
        {
            supplierID = 0;
            supplierName = "";
            supplierAddress1 = "";
            supplierAddress2 = "";
            supplierPostcode = "";
            supplierEmail = "";
            supplierTeleNo = "";


        }
        public Supplier(int supplierID, string supplierName)
        {
            SupplierID = supplierID;
            SupplierName = supplierName;
        }
        public int SupplierID
        {
            get { return supplierID; }
            set { supplierID = value; }
        }

        public string SupplierName
        {
            get { return supplierName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    supplierName = value;
                }
                else
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("SupplierName cannot be left blank.");
                }

            }
        }

        public string SupplierAddress1
        {
            get { return supplierAddress1; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    supplierAddress1 = value;
                }
                else
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Supplier Address Fields must be entered.");
                }

            }
        }

        public string SupplierAddress2
        {
            get { return supplierAddress2; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    supplierAddress2 = value;
                }
                else
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Supplier Address Fields must be entered.");
                }

            }
        }

        public string SupplierPostcode
        {
            get { return supplierPostcode; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    supplierPostcode = value;
                }
                else
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Postcode is required.");
                }

            }
        }

        public string SupplierEmail
        {
            get { return supplierEmail; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    // Email format validation
                    if (IsValidEmail(value))
                    {
                        supplierEmail = value;
                    }
                    else
                    {
                        // Add validation message to the error messages list
                        errorMessages.Add("Invalid email format. Please enter a valid email address.");
                    }
                }
                else
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("The email address is required.");
                }

            }
        }

        public string SupplierTeleNo
        {
            get { return supplierTeleNo; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    // Additional validation for the telephone number format
                    if (IsValidTelephoneNumber(value))
                    {
                        supplierTeleNo = value;
                    }
                    else
                    {
                        // Add validation message to the error messages list
                        errorMessages.Add("Please enter the telephone number in the format: (028) 00000000.");
                    }
                }
                else
                {
                    // Add validation message to the error messages list
                    errorMessages.Add("Supplier Telephone Number must be entered.");
                }

            }
        }

        //Method to chaeck for valid email format
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Method to validate the telephone number format
        private bool IsValidTelephoneNumber(string teleNo)
        {
            string pattern = @"^\(028\) \d{8}$";
            return System.Text.RegularExpressions.Regex.IsMatch(teleNo, pattern);
        }

        // Method to show error messages
        public List<string> DisplayErrorMessages()
        {
            return errorMessages;
        }

        // Override ToString method 
        public override string ToString()
        {
            return $"{SupplierID} - {SupplierName}";
        }
    }
}

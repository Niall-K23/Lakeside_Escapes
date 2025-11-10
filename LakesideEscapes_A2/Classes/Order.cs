using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakesideEscapes_A2
{
    class Order
    {
        private int orderID;
        private DateTime orderDate;

        public int OrderID
        {
            get { return orderID; }
            set { orderID = value; }
        }

        public DateTime OrderDate
        {
            get { return orderDate; }
            set { orderDate = value; }
        }
    }
}

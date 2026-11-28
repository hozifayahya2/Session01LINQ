using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_01_LINQ
{
    public class Order
    {
        public int OrderID { get; set; }
        public string CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}

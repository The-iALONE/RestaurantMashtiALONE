using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModle.ViewModel
{
    public class OrderDetailsListItem
    {
        public int OrderDetailsID { get; set; }

        public int FoodID { get; set; }

        public int UnitPrice { get; set; }

        public int Quantity { get; set; }

        public double TotalPrice { get; set; }

        public int OrderID { get; set; }
        public string FoodName { get; set; }
    }
}

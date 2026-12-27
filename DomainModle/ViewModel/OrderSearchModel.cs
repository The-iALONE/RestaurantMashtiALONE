using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModle.ViewModel
{
    public class OrderSearchModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int? CustomerID { get; set; } // با این علامت سوال اگه بهش مقدار ندیم مقدارش نال میشه
        public int? OrderID { get; set; }

    }
}

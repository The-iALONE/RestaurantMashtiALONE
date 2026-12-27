using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModle.ViewModel
{
    public class OrderReportListItem
    {
        public int OrderID { get; set; }
        public string EmployeeFullName { get; set; }
        public string CustomerName { get; set; }
        public double TotalPrice { get; set; }
        public string Mobile { get; set; }
    }
}

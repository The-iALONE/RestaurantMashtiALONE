using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainModle.Models;

namespace DomainModle.ViewModel
{
    public class OrderListItem
    {
        //public int OrderID { get; set; }

        //public DateTime OrderDate { get; set; }

        //public string EmployeeFirstName { get; set; }
        //public string EmployeeLastName { get; set; }
        //public string CustomerName { get; set; }
        //public int TotalPrice { get; set; }
        //public double Tax { get; set; }
        public int OrderID { get; set; }
        public string OrderDate { get; set; }
        public string OrderDescription { get; set; }
        public int CustomerID { get; set; }
        public string CustomerFullName { get; set; }
        public string CustomerTell { get; set; }
        public string CustomerAddress { get; set; }
        public int EmployeeID { get; set; }
        public string EmployeeFullName { get; set; }
        public int? TotalPrice { get; set; }
        public int? Tax { get; set; }
        public int? FinalPrice { get; set; }
    }
}

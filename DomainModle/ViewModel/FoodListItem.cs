using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainModle.Models;

namespace DomainModle.ViewModel
{
    public class FoodListItem
    {
        public int FoodID { get; set; }
        public int CategoryID { get; set; }
        public string FoodName { get; set; }
        public string CategoryName { get; set; }
        public int UnitPrice { get; set; }
        public double Tax { get; set; }
        public string Ingredients { get; set; }
    }
}

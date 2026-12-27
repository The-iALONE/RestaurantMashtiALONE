using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Services;
using DomainModle.Models;
using DomainModle.ViewModel;

namespace DataAccess
{
    public class FoodRepository : iFoodRepository
    {
        private RestaurantMashtiAloneContext db = new RestaurantMashtiAloneContext();

        public int Add(Food food)
        {
            db.Foods.Add(food);
            db.SaveChanges();
            return food.CategoryID;
        }

        public Food Get(int id)
        {
            var food = db.Foods.FirstOrDefault(x=> x.FoodID == id);
            return food;
        }

        public List<FoodListItem> GetAll()
        {
            return
                (from food in db.Foods select new FoodListItem
                  {
                       FoodID = food.FoodID,
                       CategoryName = food.Category.CategoryName,
                       CategoryID = food.CategoryID,
                       FoodName = food.FoodName,
                       Ingredients = food.Ingredients,
                       UnitPrice = food.UnitPrice,
                  })
                  .ToList();
        }

        public bool HasOrder(int id)
        {
            return db.OrderDetails.Any(x=>x.FoodID == id);
        }

        public bool Remove(int foodID)
        {
            try
            {
                var food = db.Foods.FirstOrDefault(x => x.FoodID == foodID);
                db.Foods.Remove(food);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Update(Food newFood)
        {
            try
            {
                var old = db.Foods.FirstOrDefault(x=> x.FoodID == newFood.FoodID);
                old.FoodName = newFood.FoodName;
                old.CategoryID = newFood.CategoryID;
                old.UnitPrice = newFood.UnitPrice;
                old.Ingredients = newFood.Ingredients;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex) {
                return false;
            }
        }
    }
}

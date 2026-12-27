using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Services;
using DomainModle.Models;

namespace DataAccess
{
    public class CategoryRepository : iCategoryRepository
    {
        private DomainModle.Models.RestaurantMashtiAloneContext db = new RestaurantMashtiAloneContext();
        public int Add(Category category)
        {
            db.Categories.Add(category);
            db.SaveChanges();
            return category.CategoryID;
        }

        public Category Get(int id)
        {
            // var abhavich = new { color = "orange", price = 60000, ingeredients = "carrot juice" };
            // abhavich.color
            var cat = db.Categories.FirstOrDefault(x=> x.CategoryID == id);
            return cat;
        }

        public List<Category> GetAll()
        {
            return db.Categories.OrderByDescending(x=>x.CategoryID).ToList();
        }

        public bool HasFood(int CategoryID)
        {
            //  یعنی: وجود دارد؟ any
            bool r = db.Foods.Any(x => x.CategoryID == CategoryID);
            return r;
        }

        public bool Remove(int categoryID)
        {
            try
            {
                var cat = db.Categories.FirstOrDefault(x => x.CategoryID == categoryID);
                db.Categories.Remove(cat);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Update(Category newCategory)
        {
            try
            {
                var old = db.Categories.FirstOrDefault(x => x.CategoryID == newCategory.CategoryID);
                old.CategoryName = newCategory.CategoryName;
                old.Description = newCategory.Description;
                // آیدی رو حق نداریم تغییر بدیم
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}

using System.Collections.Generic;
using DomainModle.Models;
using DomainModle.ViewModel;

namespace DataAccess.Services
{
    public interface iFoodRepository
    {
        List<FoodListItem> GetAll();
        Food Get(int foodID);
        int Add(Food food);
        bool Remove(int foodID);
        bool Update(Food food); 
        bool HasOrder(int id);
    }
}

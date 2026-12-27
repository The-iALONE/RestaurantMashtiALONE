using System.Collections.Generic;
using DomainModle.Models;

namespace DataAccess.Services
{
    public interface iCategoryRepository
    {
        List<DomainModle.Models.Category> GetAll();
        // Category GetById(int id); اسمشو می زاریم get
        Category Get(int CategoryID);
        int Add (Category category);
        bool Remove (int CategoryID);
        bool Update (Category category);
        bool HasFood (int CategoryID);
    }
}

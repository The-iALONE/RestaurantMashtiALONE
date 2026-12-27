using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Services;
using DomainModle.Models;
using DomainModle.ViewModel;

namespace DataAccess
{
    public class EmployeeRepository : iEmployeeRepository
    {
        public RestaurantMashtiAloneContext db = new RestaurantMashtiAloneContext();
        public int Add(Employee employee)
        {
            db.Employees.Add(employee);
            db.SaveChanges();
            return employee.EmployeeID;
        }

        public List<Employee> GetAll()
        {
            return db.Employees.OrderByDescending(x=>x.EmployeeID).ToList();
        }

        public Employee GetById(int id)
        {
            var employee = db.Employees.FirstOrDefault(x => x.EmployeeID == id);
            return employee;
        }

        public Employee GetEmployeeByUserName(string UserName)
        {
            return db.Employees.FirstOrDefault(x=>x.UserName == UserName);
        }

        public bool HasOrder(int EmployeeID)
        {
            return db.Orders.Any(x=>x.EmployeeID == EmployeeID);
        }

        public bool isActive(int EmployeeID)
        {
            var isActive = Convert.ToInt32(db.Employees.Where(x => x.EmployeeID == EmployeeID).Select(x => x.isActive).FirstOrDefault());
            return isActive == 1;
            //bool isActive = db.Employees.Any(x=> x.EmployeeID == EmployeeID);
            //return isActive;
        }

        public bool Login(string UserName, string Password)
        {
            return db.Employees.Any(x=>x.UserName == UserName && x.Password == Password && x.isActive == true);
        }

        public bool Remove(int EmployeeID)
        {
            try
            {
                var employee = db.Employees.FirstOrDefault(x => x.EmployeeID == EmployeeID);
                employee.isActive = !employee.isActive;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Update(Employee newEmployee)
        {
            try
            {
                var old = db.Employees.FirstOrDefault(x => x.EmployeeID == newEmployee.EmployeeID);
                old.UserName = newEmployee.UserName;
                old.Password = newEmployee.Password;
                old.FirstName = newEmployee.FirstName;
                old.LastName = newEmployee.LastName;
                old.isActive = newEmployee.isActive;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public List<EmployeeCmbItme> GetCmbItems()
        {
            List<EmployeeCmbItme> Employees = db.Employees.Select(e=> new EmployeeCmbItme
            {
                EmployeeID = e.EmployeeID,
                EmployeeDetails = e.FirstName + " " + e.LastName + " | " + e.UserName,
            }).ToList();
            Employees.Insert(0, new EmployeeCmbItme
            {
                EmployeeID = -1,
                EmployeeDetails = "کارمند را انتخاب کنید..!"
            });
            return Employees;
        }
    }
}

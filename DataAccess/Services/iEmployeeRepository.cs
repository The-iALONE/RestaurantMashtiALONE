using System.Collections.Generic;
using DomainModle.Models;

namespace DataAccess.Services
{
    public interface iEmployeeRepository
    {
        List<DomainModle.Models.Employee> GetAll();
        Employee GetById(int EmployeeID);
        Employee GetEmployeeByUserName(string UserName);
        int Add(Employee employee);
        bool Remove(int EmployeeID);
        bool isActive(int EmployeeID);
        bool Update(Employee newEmployee);
        bool HasOrder(int EmployeeID);
        bool Login(string UserName, string Password);
    }
}

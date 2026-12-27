using System.Collections.Generic;
using DomainModle.Models;
using DomainModle.ViewModel;

namespace DataAccess.Services
{
    public interface iCustomerRepository
    {
        List<CustomerListItem> SearchByMobile(string phrase);
        List<CustomerListItem> SearchByName(string phrase);
        Customer GetById(int id);
        int Add(Customer customer);
        bool Remove(int CustomerID);
        bool Update(Customer newCustomer);
    }
}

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
    public class CustomerRepository : iCustomerRepository
    {
        private DomainModle.Models.RestaurantMashtiAloneContext db = new RestaurantMashtiAloneContext();
        public int Add(Customer customer)
        {
            db.Customers.Add(customer);
            db.SaveChanges();
            return customer.CustomerID;
        }

        public Customer GetById(int id)
        {
            var customer = db.Customers.FirstOrDefault(x=> x.CustomerID == id);
            return customer;
        }

        public List<Customer> GetAll()
        {
            return db.Customers.OrderByDescending(x=>x.CustomerID).ToList();
        }

        public bool Remove(int CustomerID)
        {
            try
            {
                var customer = db.Customers.FirstOrDefault(x => x.CustomerID == CustomerID);
                db.Customers.Remove(customer);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<CustomerListItem> Search(string Phrase)
        {
            return (from c in db.Customers
                    where
                    c.CustomerName.Contains(Phrase) ||
                    c.Tel.StartsWith(Phrase) ||
                    c.CustomerCode.ToString().StartsWith(Phrase)
                    select new CustomerListItem
                    {
                        CustomerID = c.CustomerID,
                        Name = c.CustomerName + "     " + c.Tel + "     " + c.CustomerCode
                    }).ToList();
        }

        public bool Update(Customer newCustomer)
        {
            try
            {
                var old = db.Customers.FirstOrDefault(x => x.CustomerID == newCustomer.CustomerID);
                old.CustomerName = newCustomer.CustomerName;
                old.Tel = newCustomer.Tel;
                old.Address = newCustomer.Address;
                old.Description = newCustomer.Description;
                old.CustomerCode = newCustomer.CustomerCode;
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<CustomerListItem> SearchByName(string phrase)
        {
            return (from c in db.Customers
                    where c.CustomerName.StartsWith(phrase)
                    select new CustomerListItem
                    {
                        CustomerID = c.CustomerID,
                        Name = c.CustomerName + "       " + c.Tel + "       " + c.Address
                    }).ToList();
        }

        public List<CustomerListItem> SearchByMobile(string phrase)
        {
                return (from c in db.Customers
                        where c.Tel.StartsWith(phrase)
                        select new CustomerListItem
                        {
                            CustomerID = c.CustomerID,
                            Name = c.CustomerName + "       " + c.Tel + "       " + c.Address
                        }).ToList();
        }
    }
}

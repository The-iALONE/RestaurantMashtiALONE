using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Services;
using DomainModle.Models;
using DomainModle.ViewModel;

namespace DataAccess
{
    public class OrderRepository : iOrderRepository
    {
        private readonly DomainModle.Models.RestaurantMashtiAloneContext db = new RestaurantMashtiAloneContext();
        FrameWork.DateUtility dateUtility = new FrameWork.DateUtility();
        public int RegisterOrder(Order order)
        {
            db.Orders.Add(order);
            db.SaveChanges();
            return order.OrderID;
        }
        public int RegisterOrderDetails(OrderDetail orderDetail) {
            db.OrderDetails.Add(orderDetail);
            db.SaveChanges();
            return orderDetail.OrderDetailsID;
        }
        public List<OrderDetailsListItem> GetOrderItems(int OrderID) {
            var q = (from order in db.OrderDetails where order.OrderID == OrderID select new OrderDetailsListItem {
                FoodID = order.FoodID,
                OrderID = order.OrderID,
                FoodName = order.Food.FoodName,
                Quantity = order.Quantity,
                OrderDetailsID = order.OrderDetailsID,
                TotalPrice = order.TotalPrice,
                UnitPrice = order.UnitPrice,
            }).ToList();
            // var tax = new OrderDetailsListItem { FoodID = -1, FoodName = "مالیات", OrderID = OrderID, TotalPrice = q.Sum(x => x.TotalPrice) * .1};
            // q.Insert(q.Count,tax);
            return q;
        }
        public bool ItemExistInOrderItems(int OrderID, int FoodID)
        {
            return db.OrderDetails.Any(x => x.FoodID == FoodID && x.OrderID == OrderID);
        }
        public OrderDetail ExistFoodInOrder(int OrderID, int FoodID)
        {
            return db.OrderDetails.FirstOrDefault(x=> x.FoodID == FoodID && x.OrderID == OrderID);
        }
        public void UpdateQuantity(int OrderID, int FoodID, int Quantity)
        {
            var f = db.OrderDetails.FirstOrDefault(x => x.FoodID == FoodID && x.OrderID == OrderID);
            f.Quantity = Quantity;
            f.TotalPrice = Quantity * f.UnitPrice;
            db.SaveChanges();
        }
        public OrderDetail GetOrderDetail(int OrderDetailsID)
        {
            return db.OrderDetails.FirstOrDefault(x=>x.OrderDetailsID == OrderDetailsID);
        }
        public OrderDetail GetOrderItemByOrderDetailsID(int OrderDetailsID)
        {
            var OrderItem = db.OrderDetails.FirstOrDefault(x => x.OrderDetailsID == OrderDetailsID);
            return OrderItem;
        }
        public double GetTotalPrice(int OrderID)
        {
            return db.OrderDetails.Where(x=>x.OrderID == OrderID).Sum(x => x.TotalPrice);
        }
        public List<DomainModle.ViewModel.OrderReportListItem> Search(DomainModle.ViewModel.OrderSearchModel sm)
        {
            var q1 = from o in db.Orders select o;
            if(sm.FromDate != null)
            {
                q1 = q1.Where(x=>x.OrderDate >= sm.FromDate);
            }
            if (sm.ToDate != null)
            {
                q1 = q1.Where(x => x.OrderDate <= sm.ToDate);
            }
            if (sm.CustomerID != null)
            {
                q1 = q1.Where(x => x.CustomerID == sm.CustomerID);
            }
            var q2 = from o in q1 select new OrderReportListItem
            {
                CustomerName = o.Customer.CustomerName,
                EmployeeFullName = o.Employee.LastName + " " + o.Employee.FirstName,
                Mobile = o.Customer.Tel,
                OrderID = o.OrderID,
                TotalPrice = o.OrderDetails.Sum(x=>x.TotalPrice),
            };
            return q2.ToList();
        }
        public void UpdateOrderDetails(OrderDetail OldOrderDetails)
        {
            var od = db.OrderDetails.FirstOrDefault(x=>x.OrderDetailsID == OldOrderDetails.OrderDetailsID);
            od.OrderID = OldOrderDetails.OrderID;
            od.FoodID = OldOrderDetails.FoodID;
            od.Quantity = OldOrderDetails.Quantity;
            od.TotalPrice = OldOrderDetails.TotalPrice;
            od.UnitPrice = OldOrderDetails.UnitPrice;
            db.SaveChanges();
        }
        public bool UpdateOrderItem(OrderDetail newRecord)
        {
            try
            {
                var oldRecord = db.OrderDetails.FirstOrDefault(x => x.OrderDetailsID == newRecord.OrderDetailsID);
                oldRecord.OrderID = newRecord.OrderID;
                oldRecord.FoodID = newRecord.FoodID;
                oldRecord.UnitPrice = newRecord.UnitPrice;
                oldRecord.Quantity = newRecord.Quantity;
                oldRecord.TotalPrice = newRecord.TotalPrice;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool RemoveOrderDetails(int OrderDetailsID)
        {
            try
            {
                var OrderDetails = db.OrderDetails.FirstOrDefault(x => x.OrderDetailsID == OrderDetailsID);
                db.OrderDetails.Remove(OrderDetails);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool RemoveOrderItem(int OrderDetailsID)
        {
            try
            {
                var OrderItem = db.OrderDetails.FirstOrDefault(x => x.OrderDetailsID == OrderDetailsID);
                db.OrderDetails.Remove(OrderItem);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public List<OrderListItem> GetOrders()
        {
            var orders = db.Orders.Select(o => new
            {
                o.OrderID,
                o.OrderDate,
                o.OrderDescription,
                o.CustomerID,
                CustomerFullName = o.Customer.CustomerName,
                CustomerTell = o.Customer.Tel,
                CustomerAddress = o.Customer.Address,
                o.EmployeeID,
                EmployeeFullName = o.Employee.FirstName + " " + o.Employee.LastName,
                // TotalPrice = o.OrderDetails.Sum(od => od.TotalPrice),
                TotalPrice = (int?)o.OrderDetails.Sum(od => od.TotalPrice) ?? 0,
            }).ToList();
            return orders.Select(o => new OrderListItem
            {
                OrderID = o.OrderID,
                OrderDate = dateUtility.ToPersianDate(o.OrderDate),
                OrderDescription = o.OrderDescription,
                CustomerID = o.CustomerID,
                CustomerFullName = o.CustomerFullName,
                CustomerTell = o.CustomerTell,
                CustomerAddress = o.CustomerAddress,
                EmployeeID = o.EmployeeID,
                EmployeeFullName = o.EmployeeFullName,
                TotalPrice = o.TotalPrice,
                Tax = o.TotalPrice * 9 / 10,
                FinalPrice = o.TotalPrice + (o.TotalPrice * 9 / 10)
            }).ToList();
        }
        public List<OrderListItem> SearchOrders(DateTime? startDate, DateTime? finishDate, int? orderId, int? employeeId, int? customerId)
        {

            var query = db.Orders.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.OrderDate >= startDate.Value);

            if (finishDate.HasValue)
                query = query.Where(o => o.OrderDate <= finishDate.Value);

            if (customerId.HasValue)
                query = query.Where(o => o.CustomerID == customerId.Value);

            if (orderId.HasValue)
                query = query.Where(o => o.OrderID == orderId.Value);

            if (employeeId.HasValue)
                query = query.Where(o => o.EmployeeID == employeeId.Value);

            var orders = query.Select(o => new
            {
                o.OrderID,
                o.OrderDate,
                o.CustomerID,
                CustomerFullName = o.Customer.CustomerName,
                CustomerTell = o.Customer.Tel,
                o.EmployeeID,
                EmployeeFullName = o.Employee.FirstName + " " + o.Employee.LastName,
                TotalPrice = o.OrderDetails.Sum(od => (int?)od.TotalPrice) ?? 0
            }).ToList();

            return orders.Select(o => new OrderListItem
            {
                OrderID = o.OrderID,
                OrderDate = dateUtility.ToPersianDate(o.OrderDate),
                CustomerID = o.CustomerID,
                CustomerFullName = o.CustomerFullName,
                CustomerTell = o.CustomerTell,
                EmployeeID = o.EmployeeID,
                EmployeeFullName = o.EmployeeFullName,
                TotalPrice = o.TotalPrice,
                Tax = o.TotalPrice * 9 / 10,
                FinalPrice = o.TotalPrice + (o.TotalPrice * 9 / 10)
            }).ToList();
        }
        public Order GetOrderByID(int OrderID)
        {
            return db.Orders.FirstOrDefault(x => x.OrderID == OrderID);
        }
    }
}

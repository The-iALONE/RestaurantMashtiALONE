using DomainModle.Models;

namespace DataAccess.Services
{
    public interface iOrderRepository
    {
        int RegisterOrder(Order order);
    }
}

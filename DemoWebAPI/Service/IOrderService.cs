using DemoWebAPI.DTOs;

namespace DemoWebAPI.Service
{
    public interface IOrderService
    {
        // indicates a method that returns an asynchronous sequence of OrderDto items using IEnumerable, enabling deferred execution and LINQ operations
        Task<IEnumerable<OrderDTO>> GetAllAsync();
        Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId);
        Task<OrderDTO?> GetByIdAsync(int id);
    }
}

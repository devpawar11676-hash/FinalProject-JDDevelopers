using DemoWebAPI.DTOs;
using DemoWebAPI.Repositories;

namespace DemoWebAPI.Service
{
    // Implements business logic for handling order data retrieval and mapping.
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        // Dependency injection of the order repository layer.
        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        // Retrieves up to 100 orders and maps them to DTOs
        // containing their associated order lines.
        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();

            return orders.Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                SalespersonPersonId = o.SalespersonPersonId,
                OrderDate = o.OrderDate,
                ExpectedDeliveryDate = o.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,
                OrderLines = o.OrderLines.Select(ol => new OrderLineDTO
                {
                    OrderLineId = ol.OrderLineId,
                    OrderId = ol.OrderId,
                    Description = ol.Description,
                    Quantity = ol.Quantity,
                    UnitPrice = ol.UnitPrice
                }).ToList()
            }).ToList();
        }

        // Retrieves orders filtered by an optional customer ID and maps them to DTOs.
        public async Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId)
        {
            var orders = await _repository.GetByCustomerAsync(customerId);

            return orders.Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                SalespersonPersonId = o.SalespersonPersonId,
                OrderDate = o.OrderDate,
                ExpectedDeliveryDate = o.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,
                OrderLines = o.OrderLines.Select(ol => new OrderLineDTO
                {
                    OrderLineId = ol.OrderLineId,
                    OrderId = ol.OrderId,
                    Description = ol.Description,
                    Quantity = ol.Quantity,
                    UnitPrice = ol.UnitPrice
                }).ToList()
            }).ToList();
        }

        // Retrieves a single order by its unique ID, returning null if it doesn't exist.
        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var o = await _repository.GetByIdAsync(id);
            if (o == null) return null;

            return new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                SalespersonPersonId = o.SalespersonPersonId,
                OrderDate = o.OrderDate,
                ExpectedDeliveryDate = o.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,
                OrderLines = o.OrderLines.Select(ol => new OrderLineDTO
                {
                    OrderLineId = ol.OrderLineId,
                    OrderId = ol.OrderId,
                    Description = ol.Description,
                    Quantity = ol.Quantity,
                    UnitPrice = ol.UnitPrice
                }).ToList()
            };
        }
    }
}
using DemoWebAPI.DTOs;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [Route("api/[controller]")] // Maps to "api/orders"
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger; // Built-in logging for diagnostics and auditing

        // Dependency injection of both our Order Service and the framework Logger
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAll([FromQuery] int? customerId)
        {
            // Conditional query routing.
            // If a query parameter is passed (e.g., /api/orders?customerId=5), 
            // it filters orders specifically for that customer.
            if (customerId.HasValue)
            {
                var filteredOrders = await _orderService.GetByCustomerAsync(customerId);
                return Ok(filteredOrders);
            }

            // Otherwise, it falls back to fetching all orders in the system.
            var allorders = await _orderService.GetAllAsync();
            return Ok(allorders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> GetById(int id)
        {
            // Structured logging capturing variable metadata safely
            _logger.LogInformation("Fetching order with ID {OrderId} via OrderService.", id);
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
            {
                // Warning log entry for missing records
                _logger.LogWarning("Order with ID {OrderId} was not found.", id);
                return NotFound();
            }

            return Ok(order);
        }
    }
}
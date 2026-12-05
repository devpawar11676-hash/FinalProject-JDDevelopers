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
        private readonly ILogger<OrdersController> _logger; // Records diagnostic information and warnings.
        
        // Dependency injection of both our Order Service and the framework Logger
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAll([FromQuery] int? customerId)
        {
            // When a customer ID is supplied through the query string,
            // retrieve orders associated with that customer.
            if (customerId.HasValue)
            {
                var filteredOrders = await _orderService.GetByCustomerAsync(customerId);
                return Ok(filteredOrders);
            }

            // Without a customer filter, retrieve up to 100 orders,
            // ordered by descending order ID according to the repository implementation.
            var allOrders = await _orderService.GetAllAsync();
            return Ok(allOrders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> GetById(int id)
        {
            // Uses structured logging to record the requested order ID
            // as a named property for diagnostic purposes.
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
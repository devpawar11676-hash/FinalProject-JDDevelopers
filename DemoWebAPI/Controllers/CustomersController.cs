using DemoWebAPI.DTOs;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Automatically maps to "api/customers" based on class name
    public class CustomersController : ControllerBase
    {
        // Depends on the service interface rather than directly accessing
        // the repository or database context. This reduces coupling and
        // allows the service implementation to change without modifying
        // the controller, provided the interface contract remains compatible.
        private readonly ICustomerService _service;

        // Dependency Injection: ASP.NET Core automatically injects the registered customer service implementation.
        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        // GET /api/Customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetAll()
        {
            // Asynchronous I/O allows the request thread to handle other work
            // while waiting for database operations to complete.
            var customers = await _service.GetAllAsync();
            return Ok(customers); // Returns 200 OK with JSON array payload
        }

        // GET /api/Customers/{id}
        [HttpGet("{id}")] // Route parameter mapping (e.g., api/customers/1)
        public async Task<ActionResult<CustomerDTO>> GetById(int id)
        {
            var customer = await _service.GetByIdAsync(id);

            // Returns HTTP 404 Not Found when the service cannot locate
            // a customer matching the requested ID.
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        // POST /api/Customers
        [HttpPost]
        public async Task<ActionResult<CustomerDTO>> Create([FromBody] CustomerDTO newCustomer)
        {
            // [FromBody] ensures ASP.NET Core expects and deserializes JSON data from the request body
            var createdCustomer = await _service.AddAsync(newCustomer);

            // Returns HTTP 201 Created with the created customer and a Location
            // header identifying the URL of the new resource through GetById.
            return CreatedAtAction(nameof(GetById), new { id = createdCustomer.CustomerId }, createdCustomer);
        }
    }
}
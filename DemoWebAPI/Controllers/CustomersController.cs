using DemoWebAPI.DTOs;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // Automatically maps to "api/customers" based on class name
    public class CustomersController : ControllerBase
    {
        // Controller relies on the Service layer (ICustomerService), 
        // never directly on the database context or repository, maintaining loose coupling:
        // when the service layer changes, the controller remains unaffected.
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
            // Asynchronous retrieval prevents thread blocking under high request load
            var customers = await _service.GetAllAsync();
            return Ok(customers); // Returns 200 OK with JSON array payload
        }

        // GET /api/Customers/{id}
        [HttpGet("{id}")] // Route parameter mapping (e.g., api/customers/1)
        public async Task<ActionResult<CustomerDTO>> GetById(int id)
        {
            var customer = await _service.GetByIdAsync(id);

            // Safety guard: Returns standard HTTP 404 Not Found if ID does not exist in database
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

            // RESTful standard: Returns 201 Created with a Location header pointing to the new resource via GetById
            return CreatedAtAction(nameof(GetById), new { id = createdCustomer.CustomerId }, createdCustomer);
        }
    }
}
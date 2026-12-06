using DemoWebAPI.Data;
using DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Repositories
{
    // Implements data access operations for orders, handling querying, 
    // customer filtering, and performance limits against the WWI database.
    public class OrderRepository : IOrderRepository
    {
        private readonly WideWorldContext _context;

        // Dependency injection of the Entity Framework Core database context.
        public OrderRepository(WideWorldContext context)
        {
            _context = context;
        }

        // Retrieves up to 100 orders in descending OrderId order,
        // including their corresponding order lines.
        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderLines) // Eagerly loads line items for each order
                .OrderByDescending(o => o.OrderId)
                .Take(100) // Safety cap: Prevents loading tens of thousands of historical orders into memory at once
                .AsNoTracking() // Optimizes performance since these records are read-only
                .ToListAsync();
        }

        // Retrieves a single order by its unique ID along with its line items.
        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderLines)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        // Retrieves up to 5 orders with their associated order lines,
        // ordered by descending OrderId and optionally filtered by customer ID.
        public async Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId)
        {
            return await _context.Orders
                .Include(o => o.OrderLines)
                // If no customer ID is passed, it bypasses the filter; 
                // otherwise, it isolates orders for that specific customer.
                .Where(o => !customerId.HasValue || o.CustomerId == customerId.Value)
                .OrderByDescending(o => o.OrderId)
                .Take(5) // Limits the result to the five orders with the highest IDs.
                .ToListAsync();
        }

        // Stages a new order entity to be added to the database context.
        public async Task AddAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
        }

        // Persists all staged changes (inserts, updates) to the database asynchronously.
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
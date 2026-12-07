using DemoWebAPI.Data;
using DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Repositories
{
    // Implements data access operations for customers using Entity Framework Core.
    public class CustomerRepository : ICustomerRepository
    {
        private readonly WideWorldContext _context;

        // Dependency injection of the EF Core database context.
        public CustomerRepository(WideWorldContext context)
        {
            _context = context;
        }

        // Retrieves all customers with the contact and delivery
        // information required by the customer list response.
        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .AsNoTracking()
                .Include(c => c.PrimaryContactPerson)
                .Include(c => c.AlternateContactPerson)
                .Include(c => c.DeliveryCity)
                .Include(c => c.DeliveryMethod)
                .OrderBy(c => c.CustomerId)
                .ToListAsync();
        }

        // Retrieves a single customer by ID with contact and delivery information,
        // including up to five of their most recent orders and associated order lines.
        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .AsNoTracking()
                .Include(c => c.PrimaryContactPerson)
                .Include(c => c.AlternateContactPerson)
                .Include(c => c.DeliveryCity)
                .Include(c => c.DeliveryMethod)
                // Limit order retrieval at the database level to avoid loading
                // the customer's entire order history.
                .Include(c => c.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderId)
                    .Take(5))
                .ThenInclude(o => o.OrderLines)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        // Stages a new customer entity to be added to the database context.
        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        // Persists all staged changes (inserts, updates) back to the SQL Server database asynchronously.
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
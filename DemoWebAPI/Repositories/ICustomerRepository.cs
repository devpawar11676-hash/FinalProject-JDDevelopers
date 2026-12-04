using DemoWebAPI.Models;

namespace DemoWebAPI.Repositories
{
    // Defines the database operations required for customer management.
    // The service layer uses this interface instead of directly accessing
    // the database context.
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);
        Task SaveChangesAsync();
    }
}
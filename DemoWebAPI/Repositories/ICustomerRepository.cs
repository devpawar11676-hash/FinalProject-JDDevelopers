using DemoWebAPI.Models;

namespace DemoWebAPI.Repositories
{
    // Repository interface defining the contract for customer data access. 
    // Following the Repository Pattern decouples the controllers from direct database logic.
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);
        Task SaveChangesAsync();
    }
}
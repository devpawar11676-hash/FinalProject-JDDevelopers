using DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Data
{
    // Simple DbContext class often used during initial project setup or prototyping.
    // Inherits from EF Core's base DbContext class to manage database sessions.
    public class AppDbContext : DbContext
    {
        // Constructor that accepts DbContextOptions (such as connection string and SQL provider)
        // and passes them down to the base DbContext constructor via Dependency Injection.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Represents the Customers table in the database as an EF Core DbSet.
        // Allows performing CRUD operations against the Customers table using LINQ queries.
        public DbSet<Customer> Customers { get; set; }
    }
}
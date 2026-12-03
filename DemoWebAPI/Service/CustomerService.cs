using DemoWebAPI.DTOs;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace DemoWebAPI.Service
{
    // Implements business logic for customers, bridging controllers and repositories 
    // while incorporating memory caching and entity-to-DTO mapping.
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IMemoryCache _memoryCache;
        private const string CustomerCacheKey = "all_customers_dto_cache";

        // Constructor injects both the data repository and ASP.NET Core's built-in memory cache.
        public CustomerService(ICustomerRepository repository, IMemoryCache memoryCache)
        {
            _repository = repository; // _repository is the data access layer for customers, abstracting EF Core operations.
            _memoryCache = memoryCache;
        }

        // Asynchronously retrieves all customers with server-side caching and lightweight projection.
        public async Task<IEnumerable<CustomerDTO>> GetAllAsync()
        {
            // Performance Optimization: Check if the customer list is already cached in memory.
            if (!_memoryCache.TryGetValue(CustomerCacheKey, out IEnumerable<CustomerDTO>? customerDTOs))
            {
                var customers = await _repository.GetAllAsync();

                // Maps domain entities to lightweight DTOs, safely handling null navigation properties with null-coalescing.
                customerDTOs = customers.Select(c => new CustomerDTO
                {
                    CustomerId = c.CustomerId,
                    CustomerName = c.CustomerName,
                    PhoneNumber = c.PhoneNumber,
                    WebsiteUrl = c.WebsiteUrl ?? string.Empty,
                    DeliveryAddressLine1 = c.DeliveryAddressLine1,
                    DeliveryAddressLine2 = c.DeliveryAddressLine2,
                    PrimaryContact = c.PrimaryContactPerson?.FullName ?? string.Empty,
                    AlternateContact = c.AlternateContactPerson?.FullName,
                    DeliveryCity = c.DeliveryCity?.CityName ?? string.Empty,
                    DeliveryMethod = c.DeliveryMethod?.DeliveryMethodName ?? string.Empty,
                    // Orders are omitted from the customer list to reduce response size.
                    // Up to five orders are included when retrieving an individual customer.
                    Orders = new List<OrderDTO>()
                }).ToList();

                // Configure cache options to expire automatically after 10 minutes.
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                _memoryCache.Set(CustomerCacheKey, customerDTOs, cacheOptions);
            }

            return customerDTOs ?? Enumerable.Empty<CustomerDTO>();
        }

        // Retrieves a single customer by ID, including nested orders and order lines for detailed views.
        // Retrieves a single customer by ID, including nested orders and order lines for detailed views.
        public async Task<CustomerDTO?> GetByIdAsync(int id)
        {
            var c = await _repository.GetByIdAsync(id);
            if (c == null)
            {
                return null;
            }

            return new CustomerDTO
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                PhoneNumber = c.PhoneNumber,
                WebsiteUrl = c.WebsiteUrl ?? string.Empty,
                DeliveryAddressLine1 = c.DeliveryAddressLine1,
                DeliveryAddressLine2 = c.DeliveryAddressLine2,
                PrimaryContact = c.PrimaryContactPerson?.FullName ?? string.Empty,
                AlternateContact = c.AlternateContactPerson?.FullName,
                DeliveryCity = c.DeliveryCity?.CityName ?? string.Empty,
                DeliveryMethod = c.DeliveryMethod?.DeliveryMethodName ?? string.Empty,

                // Sorts the customer's loaded orders by date, using OrderId to break ties.
                // Maps up to five of these orders with their corresponding order lines.
                Orders = c.Orders
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderId)
                    .Take(5)
                    .Select(o => new OrderDTO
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
                            UnitPrice = ol.UnitPrice,
                        }).ToList()
                    }).ToList()
            };
        }

        // Maps incoming DTO data into a database entity, supplying valid default foreign keys 
        // to satisfy strict Wide World Importers database constraints.
        public async Task<CustomerDTO> AddAsync(CustomerDTO newCustomer)
        {
            var newCustomerEntity = new Customer
            {
                CustomerName = newCustomer.CustomerName,
                PhoneNumber = newCustomer.PhoneNumber,
                DeliveryAddressLine1 = newCustomer.DeliveryAddressLine1,
                DeliveryAddressLine2 = newCustomer.DeliveryAddressLine2 ?? "",
                WebsiteUrl = newCustomer.WebsiteUrl,
                // Default surrogate keys required by WWI database constraints for lookup tables
                // These IDs are hardcoded for demonstration purposes; in a real-world scenario,
                // they would be dynamically determined or validated.
                PostalCityId = 3,
                CustomerCategoryId = 1,
                PrimaryContactPersonId = 3,
                DeliveryMethodId = 8,
                DeliveryCityId = 3,
                CreditLimit = 20000m,
                AccountOpenedDate = DateOnly.FromDateTime(DateTime.UtcNow),
                IsStatementSent = true,
                IsOnCreditHold = false,
                PaymentDays = 60,
                FaxNumber = "306-775-7000",
                DeliveryRun = "C3",
                RunPosition = "03",
                DeliveryPostalCode = "S4P 3A3",
                PostalAddressLine1 = "PO Box 789",
                PostalAddressLine2 = "",
                PostalPostalCode = "S4P 3A3",
                LastEditedBy = 1
            };

            try
            {
                await _repository.AddAsync(newCustomerEntity);
                await _repository.SaveChangesAsync();

                // Cache Invalidation: Clears the memory cache so the newly added customer appears immediately.
                _memoryCache.Remove(CustomerCacheKey);
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("Failed to add customer", e);
            }

            newCustomer.CustomerId = newCustomerEntity.CustomerId;
            return newCustomer;
        }
    }
}
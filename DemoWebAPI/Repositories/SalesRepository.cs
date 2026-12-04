using DemoWebAPI.Data;
using DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Repositories
{
    // Implements read-only database operations for regional sales reporting,
    // including reporting periods, territory filtering, revenue aggregation,
    // and data-quality checks.
    public class SalesRepository : ISalesRepository
    {
        private readonly WideWorldContext _context;

        // Dependency injection of the Entity Framework Core database context.
        public SalesRepository(WideWorldContext context)
        {
            _context = context;
        }

        // Retrieves all distinct sales territories in alphabetical order.
        public async Task<IEnumerable<string>> GetSalesTerritoriesAsync()
        {
            return await _context.StateProvinces
                .AsNoTracking()
                .Select(sp => sp.SalesTerritory)
                .Distinct()
                .OrderBy(territory => territory)
                .ToListAsync();
        }

        // Retrieves the distinct calendar years containing sales invoices,
        // ordered from the earliest to the latest year.
        public async Task<IEnumerable<int>> GetReportingYearsAsync()
        {
            return await _context.Invoices
                .AsNoTracking()
                .Select(i => i.InvoiceDate.Year)
                .Distinct()
                .OrderBy(year => year)
                .ToListAsync();
        }

        // Determines the available reporting period using the earliest
        // and latest invoice dates stored in the database.
        public async Task<(DateOnly? Start, DateOnly? End)>
            GetReportingCoverageAsync()
        {
            var coverage = await _context.Invoices
                .AsNoTracking()
                .GroupBy(i => 1)
                .Select(g => new
                {
                    Start = g.Min(i => i.InvoiceDate),
                    End = g.Max(i => i.InvoiceDate)
                })
                // Grouping by a constant produces at most one aggregate result.
                .SingleOrDefaultAsync();

            // An empty invoice table has no available reporting period.
            return (coverage?.Start, coverage?.End);
        }

        // Checks whether any invoice lines matching the selected
        // year and territories contain a missing unit price.
        public async Task<bool> HasMissingUnitPricesAsync(
            int year, string[] territories)
        {
            return await GetFilteredInvoiceLines(year, territories)
                .AnyAsync(il => il.UnitPrice == null);
        }

        // Calculates monthly pre-tax revenue for each selected territory.
        // Filtering, grouping, and aggregation are performed in SQL Server.
        public async Task<IEnumerable<MonthlyRevenueAggregate>>
            GetMonthlyRevenueAsync(int year, string[] territories)
        {
            return await GetFilteredInvoiceLines(year, territories)
                .GroupBy(il => new
                {
                    Year = il.Invoice.InvoiceDate.Year,
                    Month = il.Invoice.InvoiceDate.Month,
                    SalesTerritory = il.Invoice.Customer.DeliveryCity
                        .StateProvince.SalesTerritory
                })
                .Select(g => new MonthlyRevenueAggregate
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    SalesTerritory = g.Key.SalesTerritory,

                    // The service must verify that matching invoice lines contain
                    // no missing unit prices before requesting revenue aggregation.
                    // The null-coalescing operator provides a non-null decimal result.
                    Revenue = g.Sum(il => il.Quantity * il.UnitPrice) ?? 0m
                })
                .OrderBy(r => r.SalesTerritory)
                .ThenBy(r => r.Month)
                .ToListAsync();
        }

        // Builds the common invoice-line query used for revenue
        // aggregation and missing unit price detection.
        // The query is executed only when a terminal operation is called.
        private IQueryable<InvoiceLine> GetFilteredInvoiceLines(
            int year, string[] territories)
        {
            // Prevents invalid calendar years when constructing date ranges.
            // Available reporting years are validated separately by the service.
            if (year < 1 || year > 9999)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(year),
                    "The reporting year must be between 1 and 9999.");
            }

            // Define the inclusive start and end dates of the reporting year.
            var startDate = new DateOnly(year, 1, 1);
            var endDate = new DateOnly(year, 12, 31);

            // Filter invoice lines using their invoice dates and the
            // sales territory associated with the customer's delivery city.
            return _context.InvoiceLines
                .AsNoTracking()
                .Where(il =>
                    il.Invoice.InvoiceDate >= startDate &&
                    il.Invoice.InvoiceDate <= endDate &&
                    territories.Contains(
                        il.Invoice.Customer.DeliveryCity
                            .StateProvince.SalesTerritory));
        }
    }
}
namespace DemoWebAPI.Repositories
{
    // Defines the database operations required for regional sales reporting.
    // The service layer uses this interface instead of directly accessing
    // the database context.
    public interface ISalesRepository
    {
        // Retrieves the distinct sales territories available in WWI.
        // Each string in the returned collection represents a unique territory.
        Task<IEnumerable<string>> GetSalesTerritoriesAsync();

        // Retrieves the distinct calendar years that contain sales invoices.
        Task<IEnumerable<int>> GetReportingYearsAsync();

        // Retrieves the earliest and latest invoice dates.
        // Nullable dates allow us to handle an empty invoice table gracefully.
        Task<(DateOnly? Start, DateOnly? End)> GetReportingCoverageAsync();

        // Checks whether invoice lines within the selected reporting
        // year and territories contain missing unit prices.
        // Returns true if at least one matching unit price is null;
        // otherwise, returns false.
        Task<bool> HasMissingUnitPricesAsync(int year, string[] territories);

        // Retrieves monthly pre-tax revenue grouped by year, month,
        // and sales territory, filtered by the selected year and territories.
        Task<IEnumerable<MonthlyRevenueAggregate>>
            GetMonthlyRevenueAsync(int year, string[] territories);
    }
}
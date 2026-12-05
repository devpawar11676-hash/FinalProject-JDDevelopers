using DemoWebAPI.DTOs;

namespace DemoWebAPI.Service
{
    // Defines the business operations required for regional sales reporting.
    public interface ISalesService
    {
        // Retrieves the available sales territories.
        Task<IEnumerable<string>> GetSalesTerritoriesAsync();

        // Retrieves the available calendar years for reporting.
        Task<IEnumerable<int>> GetReportingYearsAsync();

        // Retrieves monthly revenue and month-over-month percentage
        // changes for the selected year and sales territories.
        Task<IEnumerable<MonthlyRevenueDTO>>
            GetMonthlyRevenueAsync(int year, string[] territories);
    }
}
namespace DemoWebAPI.DTOs
{
    // Represents the monthly sales performance of a selected territory.
    // We use this DTO to control the reporting data returned to API clients.
    // without exposing the underlying database entities.
    public class MonthlyRevenueDTO
    {
        // The calendar year associated with the monthly revenue.
        public int Year { get; set; }

        // The reporting month represented as a number from 1 to 12.
        public int Month { get; set; }

        // The geographical sales territory associated with the revenue.
        public string SalesTerritory { get; set; } = string.Empty;

        // Total monthly sales revenue before tax, calculated using
        // the quantity and unit price of the corresponding invoice lines
        public decimal Revenue { get; set; }

        // Percentage change in revenue compared with the previous month
        // within the same sales territory.
        // Returns null for the first reporting month or when the
        // previous month's revenue is zero.
        public decimal? PercentageChange { get; set; }
    }
}

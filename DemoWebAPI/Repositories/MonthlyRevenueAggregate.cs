namespace DemoWebAPI.Repositories
{
    // Represents the grouped monthly revenue retrieved from the database
    // before additional business logic is applied in the service layer.
    public class MonthlyRevenueAggregate
    {
        // The calendar year associated with the aggregated revenue.
        public int Year { get; set; }

        // The month associated with the aggregated revenue, represented as a number from 1 to 12.
        public int Month { get; set; }

        // The sales territory used to group the monthly revenue.
        public string SalesTerritory { get; set; } = string.Empty;

        // The total pre-tax revenue calculated from the invoice lines
        public decimal Revenue { get; set; }
    }
}

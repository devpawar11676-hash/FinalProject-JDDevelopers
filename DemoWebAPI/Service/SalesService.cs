using DemoWebAPI.DTOs;
using DemoWebAPI.Repositories;

namespace DemoWebAPI.Service
{
    // Implements the ISalesService contract for regional sales reporting,
    // including input validation and monthly revenue processing.
    // Accesses sales data through the ISalesRepository interface.
    public class SalesService : ISalesService
    {
        private readonly ISalesRepository _repository;

        // Dependency injection of the sales repository.
        public SalesService(ISalesRepository repository)
        {
            _repository = repository;
        }

        // Retrieves the available sales territories.
        public async Task<IEnumerable<string>> GetSalesTerritoriesAsync()
        {
            // await waits for the repository operation to complete without
            // blocking the calling thread while the database operation is pending.
            return await _repository.GetSalesTerritoriesAsync();
        }

        // Retrieves the available calendar years for reporting.
        public async Task<IEnumerable<int>> GetReportingYearsAsync()
        {
            return await _repository.GetReportingYearsAsync();
        }

        // Retrieves monthly revenue for the selected reporting
        // year and sales territories.
        // The async modifier allows the method to use await for asynchronous
        // operations, enabling non-blocking waits during database I/O.
        public async Task<IEnumerable<MonthlyRevenueDTO>>
            GetMonthlyRevenueAsync(int year, string[] territories)
        {
            // Validate the calendar year before querying the database.
            if (year < 1 || year > 9999)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(year),
                    "The reporting year must be between 1 and 9999.");
            }

            // At least one sales territory must be selected.
            if (territories == null || territories.Length == 0)
            {
                throw new ArgumentException(
                    "At least one sales territory must be selected.",
                    nameof(territories));
            }

            // Reject null, empty or whitespace-only territory names.
            if (territories.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException(
                    "Sales territory names cannot be empty.",
                    nameof(territories));
            }

            // Verify that the selected year contains invoices in WWI.
            var availableYears = await _repository.GetReportingYearsAsync();

            if (!availableYears.Contains(year))
            {
                throw new ArgumentException(
                    $"The reporting year {year} is unavailable.",
                    nameof(year));
            }

            // Retrieve the canonical sales territory names from WWI.
            var availableTerritories =
                await _repository.GetSalesTerritoriesAsync();

            // Store validated territory names without duplicates.
            // HashSet<string> stores unique string values based on its equality comparer.
            // StringComparer.OrdinalIgnoreCase makes the comparison case-insensitive,
            // preventing differently capitalized versions of the same territory
            // from being added more than once.
            var normalizedTerritories = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            // Iterate through the requested sales territories to validate and normalize them.
            foreach (var territory in territories)
            {
                // Remove leading and trailing whitespace before matching.
                var trimmedTerritory = territory.Trim();

                // Match the requested name against the available territories
                // without requiring identical capitalization.
                var matchedTerritory = availableTerritories.FirstOrDefault(
                    t => string.Equals(
                        t,
                        trimmedTerritory,
                        StringComparison.OrdinalIgnoreCase));

                // Reject the request if any selected territory is unavailable.
                if (matchedTerritory == null)
                {
                    throw new ArgumentException(
                        $"The sales territory '{trimmedTerritory}' is unavailable.",
                        nameof(territories));
                }

                // Preserve the database's territory name and remove duplicates.
                normalizedTerritories.Add(matchedTerritory);
            }

            // Retrieve the earliest and latest invoice dates to determine
            // the available reporting coverage in WWI.
            var coverage = await _repository.GetReportingCoverageAsync();

            // Ensure that reporting coverage is available and valid
            // before processing monthly revenue.
            // HasValue checks whether a nullable date contains a value.
            // The logical OR operator (||) uses short-circuit evaluation,
            // preventing access to Value when either date is null.
            if (!coverage.Start.HasValue ||
                !coverage.End.HasValue ||
                coverage.Start.Value > coverage.End.Value)
            {
                throw new InvalidOperationException(
                    "Valid reporting coverage is unavailable.");
            }

            // Extract the verified reporting coverage dates.
            // Value retrieves the underlying DateOnly value after
            // confirming that the nullable dates contain values.
            var coverageStart = coverage.Start.Value;
            var coverageEnd = coverage.End.Value;

            // Determine the first reporting month within the selected year.
            // The conditional operator (?:) selects one of two values
            // depending on whether the specified condition is true.
            // Use January if coverage began in an earlier year.
            int firstMonth = year == coverageStart.Year
                ? coverageStart.Month
                : 1;

            // Determine the last reporting month within the selected year.
            // Use December if coverage ends in a later year.
            int lastMonth = year == coverageEnd.Year
                ? coverageEnd.Month
                : 12;

            // Ensure that the selected year overlaps with the reporting
            // coverage and produces a valid range of reporting months.
            if (year < coverageStart.Year ||
                year > coverageEnd.Year ||
                firstMonth > lastMonth)
            {
                throw new InvalidOperationException(
                    "The selected year does not have valid reporting coverage.");
            }

            // Convert the validated HashSet<string> into a string array.
            // ToArray() creates an array containing the collection's elements,
            // matching the parameter type required by the repository methods.
            var selectedTerritories = normalizedTerritories.ToArray();

            // Check for missing unit prices within the selected
            // reporting year and sales territories before aggregation.
            bool hasMissingUnitPrices =
                await _repository.HasMissingUnitPricesAsync(
                    year,
                    selectedTerritories);

            // Prevent incomplete or misleading revenue calculations
            // when relevant invoice lines contain missing unit prices.
            if (hasMissingUnitPrices)
            {
                throw new InvalidOperationException(
                    "Monthly revenue cannot be calculated because one or more " +
                    "invoice lines contain missing unit prices.");
            }

            // Retrieve monthly revenue aggregates for the validated
            // reporting year and selected sales territories.
            var monthlyRevenue = await _repository.GetMonthlyRevenueAsync(
                year,
                selectedTerritories);

            // Create a dictionary for looking up revenue by territory and month.
            // The tuple serves as a composite key, uniquely identifying
            // a territory's revenue for a particular month.
            var revenueLookup = monthlyRevenue.ToDictionary(
                r => (r.SalesTerritory, r.Month),
                r => r.Revenue);

            // Store the processed monthly revenue DTOs returned to API clients.
            var results = new List<MonthlyRevenueDTO>();

            // Process each selected territory in alphabetical order.
            foreach (var territory in selectedTerritories.OrderBy(
                t => t, StringComparer.OrdinalIgnoreCase))
            {
                // Track the previous month's revenue independently
                // for each territory. Null indicates that no previous
                // reporting month has been processed.
                decimal? previousRevenue = null;

                // Process only months within the available reporting coverage.
                for (int month = firstMonth; month <= lastMonth; month++)
                {
                    // Retrieve the revenue for the current territory and month.
                    // If no aggregate exists, use zero because the month
                    // falls within the available reporting coverage.
                    decimal currentRevenue = revenueLookup.TryGetValue(
                        (territory, month), out var revenue)
                        ? revenue
                        : 0m;

                    // Percentage change is unavailable for the first reporting
                    // month or when the previous month's revenue is zero.
                    decimal? percentageChange = null;

                    // Calculate the percentage change only when the previous
                    // month's revenue exists and is not zero.
                    // The logical AND operator (&&) requires both conditions
                    // to be true and uses short-circuit evaluation.
                    if (previousRevenue.HasValue &&
                        previousRevenue.Value != 0m)
                    {
                        // Calculate the month-over-month percentage change
                        // and round the result to two decimal places.
                        percentageChange = Math.Round(
                            ((currentRevenue - previousRevenue.Value)
                            / previousRevenue.Value) * 100m,
                            2,
                            MidpointRounding.AwayFromZero);
                    }

                    // Create a MonthlyRevenueDTO instance containing the calculated
                    // revenue and percentage change, then add it to the results collection.
                    results.Add(new MonthlyRevenueDTO
                    {
                        Year = year,
                        Month = month,
                        SalesTerritory = territory,
                        Revenue = currentRevenue,
                        PercentageChange = percentageChange
                    });

                    // Use the current month's revenue as the comparison
                    // value for the next month within this territory.
                    previousRevenue = currentRevenue;
                }
            }

            // Return the processed revenue results ordered by
            // sales territory and reporting month.
            return results;
        }
    }
}
using DemoWebAPI.DTOs;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        // Delegates sales reporting operations to the service layer
        // without directly accessing the repository or database context.
        private readonly ISalesService _service;

        // Records diagnostic information and unexpected errors.
        private readonly ILogger<SalesController> _logger;

        // Receives the sales service and logger through constructor injection.
        public SalesController(
            ISalesService service,
            ILogger<SalesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET /api/sales/territories
        [HttpGet("territories")]
        public async Task<ActionResult<IEnumerable<string>>> GetSalesTerritories()
        {
            try
            {
                // Retrieve available sales territories through the service layer.
                var territories = await _service.GetSalesTerritoriesAsync();

                return Ok(territories);
            }
            catch (Exception ex)
            {
                // Log the exception internally without exposing technical
                // details to the API client.
                _logger.LogError(ex, "Failed to retrieve sales territories.");

                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve sales territories.",
                    detail: "An unexpected error occurred while retrieving sales territories.");
            }
        }

        // GET /api/sales/reporting-years
        [HttpGet("reporting-years")]
        public async Task<ActionResult<IEnumerable<int>>> GetReportingYears()
        {
            try
            {
                // Retrieve the calendar years available for sales reporting.
                var years = await _service.GetReportingYearsAsync();

                return Ok(years);
            }
            catch (Exception ex)
            {
                // Record the exception for internal troubleshooting.
                _logger.LogError(ex, "Failed to retrieve reporting years.");

                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve reporting years.",
                    detail: "An unexpected error occurred while retrieving reporting years.");
            }
        }

        // GET /api/sales/monthly-revenue?year=2015&territories=Far%20West
        [HttpGet("monthly-revenue")]
        public async Task<ActionResult<IEnumerable<MonthlyRevenueDTO>>> GetMonthlyRevenue(
            [FromQuery] int? year,
            [FromQuery] string[] territories)
        {
            // Check that the request includes the required reporting year.
            if (!year.HasValue)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Missing reporting year.",
                    detail: "A reporting year must be provided.");
            }

            // Check that the request includes at least one sales territory.
            if (territories == null || territories.Length == 0)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Missing sales territories.",
                    detail: "At least one sales territory must be selected.");
            }

            try
            {
                // Delegate business validation and revenue calculations
                // to the service layer.
                var monthlyRevenue = await _service.GetMonthlyRevenueAsync(
                    year.Value, territories);

                return Ok(monthlyRevenue);
            }
            catch (ArgumentException ex)
                when (ex.ParamName == "year" || ex.ParamName == "territories")
            {
                // Translate service input validation failures into HTTP 400.
                // ArgumentOutOfRangeException also derives from ArgumentException.
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid reporting parameters.",
                    detail: ex.Message);
            }
            catch (Exception ex)
            {
                // Log unexpected failures and invalid underlying data conditions.
                _logger.LogError(
                    ex,
                    "Failed to retrieve monthly revenue for reporting year {Year}.",
                    year.Value);

                // Return a generic error without exposing internal exception details.
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unable to retrieve monthly revenue.",
                    detail: "An error occurred while processing the monthly revenue request.");
            }
        }
    }
}
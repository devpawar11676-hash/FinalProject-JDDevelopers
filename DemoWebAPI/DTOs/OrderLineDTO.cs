namespace DemoWebAPI.DTOs
{
    // Represents an individual order line returned to API clients.
    // We use this DTO to expose the relevant order line information
    // without returning the underlying database entity.
    public class OrderLineDTO
    {
        // The unique identifier of the order line.
        public int OrderLineId { get; set; }

        // The identifier of the order associated with this order line.
        public int OrderId { get; set; }

        // The description of the item ordered.
        public string Description { get; set; } = null!;

        // The number of units ordered.
        public int Quantity { get; set; }

        // The price per unit, which may be null if unavailable.
        public decimal? UnitPrice { get; set; }
    }
}
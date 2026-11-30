namespace DemoWebAPI.DTOs
{
    // The Order DTO maps order details from the database into a clean 
    // format consumable by the API clients.
    public class OrderDTO
    {
        public int OrderId { get; set; }

        // Foreign key linking the order back to its parent customer.
        public int CustomerId { get; set; }
        public int SalespersonPersonId { get; set; }

        // Using modern DateOnly types introduced in .NET for pure date representation 
        // without unwanted time zones or midnight time components.
        public DateOnly OrderDate { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }

        // Nullable because not all customer orders include an external purchase order number.
        public string? CustomerPurchaseOrderNumber { get; set; }

        // Nested collection containing the specific line items associated with this order.
        public ICollection<OrderLineDTO> OrderLines { get; set; } = new List<OrderLineDTO>();
    }
}
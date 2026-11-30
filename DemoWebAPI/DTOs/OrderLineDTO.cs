using Microsoft.Identity.Client;

namespace DemoWebAPI.DTOs
{
    public class OrderLineDTO
    {
        public int OrderLineId { get; set; }
        public int OrderId { get; set; }
        public string Description { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
    }
}

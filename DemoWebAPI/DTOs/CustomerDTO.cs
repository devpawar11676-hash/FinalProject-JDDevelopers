using System.Collections.Generic;

namespace DemoWebAPI.DTOs
{
    // Represents the customer information returned to API clients.
    // We use this DTO instead of exposing the raw database entity
    // to control which properties are included in the response
    // and avoid circular JSON serialization references.
    public class CustomerDTO
    {
        public int CustomerId { get; set; }

        // Initialized to string.Empty to avoid accidental null reference errors in the UI.
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string WebsiteUrl { get; set; } = string.Empty;
        public string DeliveryAddressLine1 { get; set; } = string.Empty;

        // Nullable string because secondary address lines are optional in the WWI database.
        public string? DeliveryAddressLine2 { get; set; }

        public string PrimaryContact { get; set; } = string.Empty;
        public string? AlternateContact { get; set; }
        public string DeliveryCity { get; set; } = string.Empty;
        public string DeliveryMethod { get; set; } = string.Empty;

        // Navigation collection holding related orders for this customer, 
        // satisfying the project requirement to include related order data in the response.
        public ICollection<OrderDTO> Orders { get; set; } = new List<OrderDTO>();
    }
}
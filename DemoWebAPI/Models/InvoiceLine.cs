using System.Text.Json.Serialization; // This allows you to use attributes like [JsonIgnore] and [JsonPropertyName] for controlling JSON serialization behavior in your models.

namespace DemoWebAPI.Models;

// Represents an individual line item on a sales invoice in Wide World Importers from Sales.InvoiceLines
// The quantity and unit price are used to calculate pre-tax revenue
// The partial class declaration follows the existing entity model conventions
// and allows the class to be extended in a separate file if needed.
public partial class InvoiceLine
{
    // Unique identifier for each invoice line.
    // Maps to the primary key InvoiceLineID in Sales.InvoiceLines.
    public int InvoiceLineId { get; set; }

    // Foreign key identifying the parent invoice.
    // Allows us to retrieve the invoice date and associated customer.
    public int InvoiceId { get; set; }

    // Number of units recorded on this invoice line.
    // Signed quantities are preserved for revenue calculations.
    public int Quantity { get; set; }

    // Selling price of one unit before tax.
    // Decimal is used instead of double to maintain monetary precision.
    // This field is nullable because the database column permits NULL values, which may occur for certain invoice lines.
    public decimal? UnitPrice { get; set; }

    // Navigation property linking this invoice line to its parent invoice.
    // JsonIgnore prevents circular references between an invoice
    // and its collection of invoice lines during JSON serialization.
    [JsonIgnore]
    public virtual Invoice Invoice { get; set; } = null!;

    // Revenue calculations are handled in the repository layer
    // rather than stored as properties of this entity.
}
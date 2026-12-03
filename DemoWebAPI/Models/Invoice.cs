using System;
using System.Collections.Generic; // This means you can use generic collections like List<T> and Dictionary<TKey, TValue> without fully qualifying their names.
using System.Text.Json.Serialization; // This allows you to use attributes like [JsonIgnore] and [JsonPropertyName] for controlling JSON serialization behavior in your models.

namespace DemoWebAPI.Models;

// Represents an inovice issued to a customer and their reporting dates in Wide World Importers.
// Only the fields required for monthly sales reporting are included.
public partial class Invoice
{
    // Unique identifier for each invoice.
    // Maps to the primary key InvoiceID in Sales.Invoices.
    public int InvoiceId { get; set; }

    // Identifies the customer associated with this invoice.
    // Used to determine the customer's geographical sales territory.
    public int CustomerId { get; set; }

    // Stores the date on which the invoice was issued
    // DateOnly matches the SQL date type because no time is stored.
    public DateOnly InvoiceDate { get; set; }

    // Navigation property linking this invoice to its customer
    // JsonIgnore prevents the complete customer object from being
    // included if the invoice entity is serialized to JSON for API responses,
    // which helps reduce payload size and avoid circular references.
    [JsonIgnore]
    public virtual Customer Customer { get; set; } = null!;

    // An invoice can contain multiple invoice lines.
    // Each line contains the quantity and price of an invoiced item.
    // Initialize the collection so it is never null.
    [JsonIgnore]
    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } 
        = new List<InvoiceLine>();
}
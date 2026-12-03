using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DemoWebAPI.Models;

// Represents a city in the WWI database.
public partial class City
{
    // Unique identifier for each city.
    public int CityId { get; set; }

    // Name of the city.
    public string CityName { get; set; } = null!;

    // Foreign key identifying the state or province of this city.
    public int StateProvinceId { get; set; }

    // Latest recorded population for the city.
    // Nullable because some cities may not have population data available.
    public long? LatestRecordedPopulation { get; set; }

    // Identifies the person who last edited the city information.
    public int LastEditedBy { get; set; }

    // Customers that use this city as their delivery location.
    // JsonIgnore prevents circular references during JSON serialization,
    // since customers can also reference this city.
    [JsonIgnore]
    public virtual ICollection<Customer> CustomerDeliveryCities { get; set; }
        = new List<Customer>();

    // Customers that use this city as their postal location.
    [JsonIgnore]
    public virtual ICollection<Customer> CustomerPostalCities { get; set; } = new List<Customer>();

    // Navigation property for the person who last edited the city information.
    [JsonIgnore]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    // Links the city to its state or province for regional sales reporting.
    // Added for US1 so that a customer's delivery city can be
    // used to determine the sales territory of the customer.
    // JsonIgnore preserves the existing City JSON response structure.
    [JsonIgnore]
    public virtual StateProvince StateProvince { get; set; } = null!;
}
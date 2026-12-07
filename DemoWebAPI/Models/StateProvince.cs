using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DemoWebAPI.Models;

// Represents a state or province in the WWI database.
// Used to determine the sales territory of a customer associated with a city.
public partial class StateProvince
{
    // Unique identifier for each state or province.
    // Maps to the primary key StateProvinceID in Application.StateProvinces.
    public int StateProvinceId { get; set; }

    // Name of the geographical sales territory.
    // Multiple states or provinces can belong to the same territory.
    public string SalesTerritory { get; set; } = null!;

    // A state or province can contain multiple cities.
    // This collection represents the one-to-many relationship.
    // JsonIgnore prevents unnecessary nested city data in API responses.
    [JsonIgnore]
    public virtual ICollection<City> Cities { get; set; }
        = new List<City>();
}
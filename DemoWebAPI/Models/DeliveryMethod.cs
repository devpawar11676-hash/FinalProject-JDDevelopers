using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace DemoWebAPI.Models;

public partial class DeliveryMethod
{
    public int DeliveryMethodId { get; set; }
    public string DeliveryMethodName { get; set; } = null!;
    public int LastEditedBy { get; set; }

    // [JsonIgnore] stops the serializer from dumping all customer records 
    // associated with a delivery method when we just want the method name.
    [JsonIgnore]
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    [JsonIgnore]
    public virtual Person LastEditedByNavigation { get; set; } = null!;
}
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace DemoWebAPI.Models;

public partial class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int SalespersonPersonId { get; set; }
    public int? PickedByPersonId { get; set; }
    public int ContactPersonId { get; set; }
    public int? BackorderOrderId { get; set; }
    public DateOnly OrderDate { get; set; }
    public DateOnly ExpectedDeliveryDate { get; set; }
    public string? CustomerPurchaseOrderNumber { get; set; }
    public bool IsUndersupplyBackordered { get; set; }
    public string? Comments { get; set; }
    public string? DeliveryInstructions { get; set; }
    public string? InternalComments { get; set; }
    public DateTime? PickingCompletedWhen { get; set; }
    public int LastEditedBy { get; set; }
    public DateTime LastEditedWhen { get; set; }

    // [JsonIgnore] applied to parent/back-reference navigation properties 
    // to keep JSON payloads lightweight and avoid cyclic relationship errors.
    [JsonIgnore]
    public virtual Order? BackorderOrder { get; set; }

    [JsonIgnore]
    public virtual Person ContactPerson { get; set; } = null!;

    [JsonIgnore]
    public virtual Customer Customer { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Order> InverseBackorderOrder { get; set; } = new List<Order>();

    [JsonIgnore]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    // Active collection of line items belonging to this order.
    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();

    [JsonIgnore]
    public virtual Person? PickedByPerson { get; set; }

    [JsonIgnore]
    public virtual Person SalespersonPerson { get; set; } = null!;
}
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace DemoWebAPI.Models;

public partial class Customer
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = null!;
    public int BillToCustomerId { get; set; }
    public int CustomerCategoryId { get; set; }
    public int? BuyingGroupId { get; set; }
    public int PrimaryContactPersonId { get; set; }
    public int? AlternateContactPersonId { get; set; }
    public int DeliveryMethodId { get; set; }
    public int DeliveryCityId { get; set; }
    public int PostalCityId { get; set; }
    public decimal? CreditLimit { get; set; }
    public DateOnly AccountOpenedDate { get; set; }
    public decimal StandardDiscountPercentage { get; set; }
    public bool IsStatementSent { get; set; }
    public bool IsOnCreditHold { get; set; }
    public int PaymentDays { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string FaxNumber { get; set; } = null!;
    public string? DeliveryRun { get; set; }
    public string? RunPosition { get; set; }
    public string WebsiteUrl { get; set; } = null!;
    public string DeliveryAddressLine1 { get; set; } = null!;
    public string? DeliveryAddressLine2 { get; set; }
    public string DeliveryPostalCode { get; set; } = null!;
    public string PostalAddressLine1 { get; set; } = null!;
    public string? PostalAddressLine2 { get; set; }
    public string PostalPostalCode { get; set; } = null!;
    public int LastEditedBy { get; set; }

    // Contact person mapping (nullable if no alternate contact exists)
    public virtual Person? AlternateContactPerson { get; set; }

    [JsonIgnore]
    public virtual Customer BillToCustomer { get; set; } = null!;

    // Active navigation properties included in API payloads (Delivery city, method, and contacts)
    public virtual City DeliveryCity { get; set; } = null!;
    public virtual DeliveryMethod DeliveryMethod { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Customer> InverseBillToCustomer { get; set; } = new List<Customer>();

    [JsonIgnore]
    public virtual Person LastEditedByNavigation { get; set; } = null!;

    // Included so customers can expose their list of orders when queried with related data.
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual City PostalCity { get; set; } = null!;
    public virtual Person PrimaryContactPerson { get; set; } = null!;
}
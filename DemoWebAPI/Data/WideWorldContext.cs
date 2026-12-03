using DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Data;

// Primary EF Core DbContext for the Wide World Importers database.
// The partial class modifier allows the context definition
// to be extended across multiple source files.
public partial class WideWorldContext : DbContext
{
    // Parameterless constructor (useful for design-time tools like EF Core Migrations or scaffolding).
    public WideWorldContext() { }

    // Dependency Injection constructor that receives database options (e.g., SQL Server provider, connection string).
    public WideWorldContext(DbContextOptions<WideWorldContext> options)
        : base(options)
    {
    }

    // DbSets provide access to entities mapped to database tables.
    // EF Core uses these properties to construct and execute database queries.
    public virtual DbSet<City> Cities { get; set; }
    public virtual DbSet<Customer> Customers { get; set; }
    public virtual DbSet<DeliveryMethod> DeliveryMethods { get; set; }

    // Invoice data used to calculate monthly pre-tax sales revenue.
    public virtual DbSet<Invoice> Invoices { get; set; }
    public virtual DbSet<InvoiceLine> InvoiceLines { get; set; }

    public virtual DbSet<Order> Orders { get; set; }
    public virtual DbSet<OrderLine> OrderLines { get; set; }
    public virtual DbSet<Person> People { get; set; }

    // Geographical reference data used to group sales by territory.
    public virtual DbSet<StateProvince> StateProvinces { get; set; }

    // Configures EF Core to use SQL Server with the named
    // WWIConString connection string from the application configuration.
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:WWIConString");

    // Fluent API configuration method used to define database schemas, keys, indexes, relationships, and temporal tables.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configures the EF Core model's default collation for case-insensitive, accent-sensitive string comparisons.
        modelBuilder.UseCollation("Latin1_General_100_CI_AS");

        // ==========================================
        // CITY ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("PK_Application_Cities");

            // Maps to the existing system-versioned temporal table
            // Application.Cities and its associated history table.
            entity
                .ToTable("Cities", "Application")
                .ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("Cities_Archive", "Application");
                    ttb.HasPeriodStart("ValidFrom").HasColumnName("ValidFrom");
                    ttb.HasPeriodEnd("ValidTo").HasColumnName("ValidTo");
                }));

            // Maps the existing index used to optimize foreign key lookups.
            entity.HasIndex(e => e.StateProvinceId, "FK_Application_Cities_StateProvinceID");

            // Sequence-based Primary Key generation instead of standard identity columns.
            entity.Property(e => e.CityId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[CityID])")
                .HasColumnName("CityID");

            entity.Property(e => e.CityName).HasMaxLength(50);
            entity.Property(e => e.StateProvinceId).HasColumnName("StateProvinceID");

            // Links the city to the person who last edited its information.
            // LastEditedBy is the foreign key referencing the Person entity.
            // ClientSetNull prevents cascading deletion of related cities.
            // Because the foreign key is required, deleting a referenced
            // person may fail while dependent cities still exist.
            // HasConstraintName specifies the database foreign key constraint name.
            entity.HasOne(d => d.LastEditedByNavigation).WithMany(p => p.Cities)
                .HasForeignKey(d => d.LastEditedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_Cities_Application_People");

            // Links each city to its state or province for regional sales reporting.
            // A state or province can contain multiple cities.
            // This relationship allows us to identify a customer's sales territory
            // through their delivery city.
            entity.HasOne(d => d.StateProvince)
                .WithMany(p => p.Cities)
                .HasForeignKey(d => d.StateProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName(
                    "FK_Application_Cities_StateProvinceID_Application_StateProvinces");
        });

        // ==========================================
        // CUSTOMER ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK_Sales_Customers");

            // Maps to the existing system-versioned temporal table
            // Sales.Customers and its associated history table.
            entity
                .ToTable("Customers", "Sales")
                .ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("Customers_Archive", "Sales");
                    ttb.HasPeriodStart("ValidFrom").HasColumnName("ValidFrom");
                    ttb.HasPeriodEnd("ValidTo").HasColumnName("ValidTo");
                }));

            // Indexes for foreign key lookups and queries.
            entity.HasIndex(e => e.AlternateContactPersonId, "FK_Sales_Customers_AlternateContactPersonID");
            entity.HasIndex(e => e.BuyingGroupId, "FK_Sales_Customers_BuyingGroupID");
            entity.HasIndex(e => e.CustomerCategoryId, "FK_Sales_Customers_CustomerCategoryID");
            entity.HasIndex(e => e.DeliveryCityId, "FK_Sales_Customers_DeliveryCityID");
            entity.HasIndex(e => e.DeliveryMethodId, "FK_Sales_Customers_DeliveryMethodID");
            entity.HasIndex(e => e.PostalCityId, "FK_Sales_Customers_PostalCityID");
            entity.HasIndex(e => e.PrimaryContactPersonId, "FK_Sales_Customers_PrimaryContactPersonID");

            // Composite performance index optimizing credit hold checks.
            entity.HasIndex(e => new { e.IsOnCreditHold, e.CustomerId, e.BillToCustomerId }, "IX_Sales_Customers_Perf_20160301_06");

            // Maps a unique index on CustomerName.
            entity.HasIndex(e => e.CustomerName, "UQ_Sales_Customers_CustomerName").IsUnique();

            // Column data type and length constraints.
            entity.Property(e => e.CustomerId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[CustomerID])")
                .HasColumnName("CustomerID");

            entity.Property(e => e.AlternateContactPersonId).HasColumnName("AlternateContactPersonID");
            entity.Property(e => e.BillToCustomerId).HasColumnName("BillToCustomerID");
            entity.Property(e => e.BuyingGroupId).HasColumnName("BuyingGroupID");
            entity.Property(e => e.CreditLimit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CustomerCategoryId).HasColumnName("CustomerCategoryID");
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddressLine1).HasMaxLength(60);
            entity.Property(e => e.DeliveryAddressLine2).HasMaxLength(60);
            entity.Property(e => e.DeliveryCityId).HasColumnName("DeliveryCityID");
            entity.Property(e => e.DeliveryMethodId).HasColumnName("DeliveryMethodID");
            entity.Property(e => e.DeliveryPostalCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryRun).HasMaxLength(5);
            entity.Property(e => e.FaxNumber).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalAddressLine1).HasMaxLength(60);
            entity.Property(e => e.PostalAddressLine2).HasMaxLength(60);
            entity.Property(e => e.PostalCityId).HasColumnName("PostalCityID");
            entity.Property(e => e.PostalPostalCode).HasMaxLength(10);
            entity.Property(e => e.PrimaryContactPersonId).HasColumnName("PrimaryContactPersonID");
            entity.Property(e => e.RunPosition).HasMaxLength(5);
            entity.Property(e => e.StandardDiscountPercentage).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.WebsiteUrl)
                .HasMaxLength(256)
                .HasColumnName("WebsiteURL");

            // Entity relationships (Foreign Key mappings).
            entity.HasOne(d => d.AlternateContactPerson).WithMany(p => p.CustomerAlternateContactPeople)
                .HasForeignKey(d => d.AlternateContactPersonId)
                .HasConstraintName("FK_Sales_Customers_AlternateContactPersonID_Application_People");

            // Self-referencing foreign key: BillToCustomer points to another Customer.
            entity.HasOne(d => d.BillToCustomer).WithMany(p => p.InverseBillToCustomer)
                .HasForeignKey(d => d.BillToCustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_BillToCustomerID_Sales_Customers");

            entity.HasOne(d => d.DeliveryCity).WithMany(p => p.CustomerDeliveryCities)
                .HasForeignKey(d => d.DeliveryCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_DeliveryCityID_Application_Cities");

            entity.HasOne(d => d.DeliveryMethod).WithMany(p => p.Customers)
                .HasForeignKey(d => d.DeliveryMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_DeliveryMethodID_Application_DeliveryMethods");

            entity.HasOne(d => d.LastEditedByNavigation).WithMany(p => p.CustomerLastEditedByNavigations)
                .HasForeignKey(d => d.LastEditedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_Application_People");

            entity.HasOne(d => d.PostalCity).WithMany(p => p.CustomerPostalCities)
                .HasForeignKey(d => d.PostalCityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_PostalCityID_Application_Cities");

            entity.HasOne(d => d.PrimaryContactPerson).WithMany(p => p.CustomerPrimaryContactPeople)
                .HasForeignKey(d => d.PrimaryContactPersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Customers_PrimaryContactPersonID_Application_People");
        });

        // ==========================================
        // DELIVERY METHOD ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<DeliveryMethod>(entity =>
        {
            entity.HasKey(e => e.DeliveryMethodId).HasName("PK_Application_DeliveryMethods");

            entity
                .ToTable("DeliveryMethods", "Application")
                .ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("DeliveryMethods_Archive", "Application");
                    ttb.HasPeriodStart("ValidFrom").HasColumnName("ValidFrom");
                    ttb.HasPeriodEnd("ValidTo").HasColumnName("ValidTo");
                }));

            entity.HasIndex(e => e.DeliveryMethodName, "UQ_Application_DeliveryMethods_DeliveryMethodName").IsUnique();

            entity.Property(e => e.DeliveryMethodId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[DeliveryMethodID])")
                .HasColumnName("DeliveryMethodID");
            entity.Property(e => e.DeliveryMethodName).HasMaxLength(50);

            entity.HasOne(d => d.LastEditedByNavigation).WithMany(p => p.DeliveryMethods)
                .HasForeignKey(d => d.LastEditedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_DeliveryMethods_Application_People");
        });


        // ==========================================
        // INVOICE ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<Invoice>(entity =>
        {
            // Maps the entity to the existing sales invoice table.
            entity.ToTable("Invoices", "Sales");

            // Defines the primary key for each invoice.
            entity.HasKey(e => e.InvoiceId)
                .HasName("PK_Sales_Invoices");

            // Matches the existing column name and sequence-based ID generation.
            entity.Property(e => e.InvoiceId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[InvoiceID])")
                .HasColumnName("InvoiceID");

            // Maps the foreign key identifying the invoice's customer.
            entity.Property(e => e.CustomerId)
                .HasColumnName("CustomerID");

            // Matches the SQL date type used for monthly and yearly reporting.
            entity.Property(e => e.InvoiceDate)
                .HasColumnType("date");

            // Each invoice belongs to one customer, who may have multiple invoices.
            // WithMany() defines the relationship without requiring an inverse
            // invoice collection in the existing Customer model.
            entity.HasOne(d => d.Customer)
                .WithMany()
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Invoices_CustomerID_Sales_Customers");
        });

        // ==========================================
        // INVOICE LINE ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<InvoiceLine>(entity =>
        {
            // Maps the entity to the existing invoice line table.
            entity.ToTable("InvoiceLines", "Sales");

            // Defines the primary key for each individual invoice line.
            entity.HasKey(e => e.InvoiceLineId)
                .HasName("PK_Sales_InvoiceLines");

            // Matches the existing column name and sequence-based ID generation.
            entity.Property(e => e.InvoiceLineId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[InvoiceLineID])")
                .HasColumnName("InvoiceLineID");

            // Maps the foreign key identifying the parent invoice.
            entity.Property(e => e.InvoiceId)
                .HasColumnName("InvoiceID");

            // Preserves the signed quantities recorded in the database.
            entity.Property(e => e.Quantity)
                .HasColumnType("int");

            // Matches the nullable decimal(18, 2) column in the WWI database.
            // Quantity and UnitPrice are used to calculate pre-tax revenue.
            // Missing unit prices will be handled in the repository and service layers.
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)")
                .IsRequired(false);

            // Each invoice line belongs to one invoice,
            // while an invoice can contain multiple invoice lines.
            entity.HasOne(d => d.Invoice)
                .WithMany(p => p.InvoiceLines)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_InvoiceLines_InvoiceID_Sales_Invoices");
        });

        // ==========================================
        // ORDER ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK_Sales_Orders");
            entity.ToTable("Orders", "Sales");

            entity.HasIndex(e => e.ContactPersonId, "FK_Sales_Orders_ContactPersonID");
            entity.HasIndex(e => e.CustomerId, "FK_Sales_Orders_CustomerID");
            entity.HasIndex(e => e.PickedByPersonId, "FK_Sales_Orders_PickedByPersonID");
            entity.HasIndex(e => e.SalespersonPersonId, "FK_Sales_Orders_SalespersonPersonID");

            entity.Property(e => e.OrderId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[OrderID])")
                .HasColumnName("OrderID");
            entity.Property(e => e.BackorderOrderId).HasColumnName("BackorderOrderID");
            entity.Property(e => e.ContactPersonId).HasColumnName("ContactPersonID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CustomerPurchaseOrderNumber).HasMaxLength(20);
            // System timestamp default for auditing order edits.
            entity.Property(e => e.LastEditedWhen).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.PickedByPersonId).HasColumnName("PickedByPersonID");
            entity.Property(e => e.SalespersonPersonId).HasColumnName("SalespersonPersonID");

            // Self-referencing link for parent-child backorders.
            entity.HasOne(d => d.BackorderOrder).WithMany(p => p.InverseBackorderOrder)
                .HasForeignKey(d => d.BackorderOrderId)
                .HasConstraintName("FK_Sales_Orders_BackorderOrderID_Sales_Orders");

            entity.HasOne(d => d.ContactPerson).WithMany(p => p.OrderContactPeople)
                .HasForeignKey(d => d.ContactPersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Orders_ContactPersonID_Application_People");

            entity.HasOne(d => d.Customer).WithMany(p => p.Orders)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Orders_CustomerID_Sales_Customers");

            entity.HasOne(d => d.LastEditedByNavigation).WithMany(p => p.OrderLastEditedByNavigations)
                .HasForeignKey(d => d.LastEditedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Orders_Application_People");

            entity.HasOne(d => d.PickedByPerson).WithMany(p => p.OrderPickedByPeople)
                .HasForeignKey(d => d.PickedByPersonId)
                .HasConstraintName("FK_Sales_Orders_PickedByPersonID_Application_People");

            entity.HasOne(d => d.SalespersonPerson).WithMany(p => p.OrderSalespersonPeople)
                .HasForeignKey(d => d.SalespersonPersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Orders_SalespersonPersonID_Application_People");
        });

        // ==========================================
        // ORDER LINE ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.HasKey(e => e.OrderLineId).HasName("PK_Sales_OrderLines");
            entity.ToTable("OrderLines", "Sales");

            entity.HasIndex(e => e.OrderId, "FK_Sales_OrderLines_OrderID");
            entity.HasIndex(e => e.PackageTypeId, "FK_Sales_OrderLines_PackageTypeID");
            entity.HasIndex(e => e.StockItemId, "IX_Sales_OrderLines_AllocatedStockItems");
            entity.HasIndex(e => new { e.PickingCompletedWhen, e.OrderId, e.OrderLineId }, "IX_Sales_OrderLines_Perf_20160301_01");
            entity.HasIndex(e => new { e.StockItemId, e.PickingCompletedWhen }, "IX_Sales_OrderLines_Perf_20160301_02");

            entity.Property(e => e.OrderLineId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[OrderLineID])")
                .HasColumnName("OrderLineID");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.LastEditedWhen).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PackageTypeId).HasColumnName("PackageTypeID");
            entity.Property(e => e.StockItemId).HasColumnName("StockItemID");
            entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            // Key relationship: OrderLines belong to a parent Order.
            entity.HasOne(d => d.Order).WithMany(p => p.OrderLines)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_OrderLines_OrderID_Sales_Orders");
        });

        // ==========================================
        // PERSON ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK_Application_People");

            entity
                .ToTable("People", "Application")
                .ToTable(tb => tb.IsTemporal(ttb =>
                {
                    ttb.UseHistoryTable("People_Archive", "Application");
                    ttb.HasPeriodStart("ValidFrom").HasColumnName("ValidFrom");
                    ttb.HasPeriodEnd("ValidTo").HasColumnName("ValidTo");
                }));

            entity.HasIndex(e => e.FullName, "IX_Application_People_FullName");
            entity.HasIndex(e => e.IsEmployee, "IX_Application_People_IsEmployee");
            entity.HasIndex(e => e.IsSalesperson, "IX_Application_People_IsSalesperson");
            entity.HasIndex(e => new { e.IsPermittedToLogon, e.PersonId }, "IX_Application_People_Perf_20160301_05");

            entity.Property(e => e.PersonId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[PersonID])")
                .HasColumnName("PersonID");
            entity.Property(e => e.EmailAddress).HasMaxLength(256);
            entity.Property(e => e.FaxNumber).HasMaxLength(20);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.LogonName).HasMaxLength(50);

            // Computed JSON column extraction using T-SQL json_query.
            entity.Property(e => e.OtherLanguages).HasComputedColumnSql("(json_query([CustomFields],N'$.OtherLanguages'))", false);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PreferredName).HasMaxLength(50);

            // Computed column concatenating PreferredName and FullName for search indexing.
            entity.Property(e => e.SearchName)
                .HasMaxLength(101)
                .HasComputedColumnSql("(concat([PreferredName],N' ',[FullName]))", true);

            entity.HasOne(d => d.LastEditedByNavigation).WithMany(p => p.InverseLastEditedByNavigation)
                .HasForeignKey(d => d.LastEditedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_People_Application_People");
        });

        // ==========================================
        // STATE PROVINCE ENTITY MAPPING
        // ==========================================
        modelBuilder.Entity<StateProvince>(entity =>
        {
            // Maps the entity to the existing system-versioned table in WWI.
            entity
                .ToTable("StateProvinces", "Application")
                .ToTable(tb => tb.IsTemporal(ttb =>
                {
                    // Specifies the table containing historical row versions.
                    ttb.UseHistoryTable("StateProvinces_Archive", "Application");

                    // Maps the columns defining each row version's validity period.
                    ttb.HasPeriodStart("ValidFrom").HasColumnName("ValidFrom");
                    ttb.HasPeriodEnd("ValidTo").HasColumnName("ValidTo");
                }));

            // Defines the primary key for each state or province.
            entity.HasKey(e => e.StateProvinceId)
                .HasName("PK_Application_StateProvinces");

            // Matches the existing column name and sequence-based ID generation.
            entity.Property(e => e.StateProvinceId)
                .HasDefaultValueSql("(NEXT VALUE FOR [Sequences].[StateProvinceID])")
                .HasColumnName("StateProvinceID");

            // Stores the geographical territory used to group monthly sales revenue.
            // Matches the verified database definition of nvarchar(50) NOT NULL.
            entity.Property(e => e.SalesTerritory)
                .HasColumnName("SalesTerritory")
                .HasMaxLength(50)
                .IsRequired();
        });

        // ==========================================
        // DATABASE SEQUENCES
        // ==========================================
        // Configures EF Core metadata for SQL Server sequences used
        // to generate IDs instead of identity columns.
        // The configured starting values do not reset existing database sequences.
        // The sales reporting feature only reads data and does not generate new IDs.
        modelBuilder.HasSequence<int>("BuyingGroupID", "Sequences").StartsAt(3L);
        modelBuilder.HasSequence<int>("CityID", "Sequences").StartsAt(38187L);
        modelBuilder.HasSequence<int>("ColorID", "Sequences").StartsAt(37L);
        modelBuilder.HasSequence<int>("CountryID", "Sequences").StartsAt(242L);
        modelBuilder.HasSequence<int>("CustomerCategoryID", "Sequences").StartsAt(9L);
        modelBuilder.HasSequence<int>("CustomerID", "Sequences").StartsAt(1062L);
        modelBuilder.HasSequence<int>("DeliveryMethodID", "Sequences").StartsAt(11L);
        modelBuilder.HasSequence<int>("InvoiceID", "Sequences").StartsAt(70511L);
        modelBuilder.HasSequence<int>("InvoiceLineID", "Sequences").StartsAt(228266L);
        modelBuilder.HasSequence<int>("OrderID", "Sequences").StartsAt(73596L);
        modelBuilder.HasSequence<int>("OrderLineID", "Sequences").StartsAt(231413L);
        modelBuilder.HasSequence<int>("PackageTypeID", "Sequences").StartsAt(15L);
        modelBuilder.HasSequence<int>("PaymentMethodID", "Sequences").StartsAt(5L);
        modelBuilder.HasSequence<int>("PersonID", "Sequences").StartsAt(3262L);
        modelBuilder.HasSequence<int>("PurchaseOrderID", "Sequences").StartsAt(2075L);
        modelBuilder.HasSequence<int>("PurchaseOrderLineID", "Sequences").StartsAt(8368L);
        modelBuilder.HasSequence<int>("SpecialDealID", "Sequences").StartsAt(3L);
        modelBuilder.HasSequence<int>("StateProvinceID", "Sequences").StartsAt(54L);
        modelBuilder.HasSequence<int>("StockGroupID", "Sequences").StartsAt(11L);
        modelBuilder.HasSequence<int>("StockItemID", "Sequences").StartsAt(228L);
        modelBuilder.HasSequence<int>("StockItemStockGroupID", "Sequences").StartsAt(443L);
        modelBuilder.HasSequence<int>("SupplierCategoryID", "Sequences").StartsAt(10L);
        modelBuilder.HasSequence<int>("SupplierID", "Sequences").StartsAt(14L);
        modelBuilder.HasSequence<int>("SystemParameterID", "Sequences").StartsAt(2L);
        modelBuilder.HasSequence<int>("TransactionID", "Sequences").StartsAt(336253L);
        modelBuilder.HasSequence<int>("TransactionTypeID", "Sequences").StartsAt(14L);

        OnModelCreatingPartial(modelBuilder);
    }

    // Partial method placeholder allowing extra model configurations in separate code files.
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
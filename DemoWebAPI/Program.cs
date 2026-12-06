// Import the necessary namespaces for the application
using DemoWebAPI.Data;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using DemoWebAPI.Service;
using Microsoft.EntityFrameworkCore;

// Creates the web application builder used to configure services and the dependency injection container.
var builder = WebApplication.CreateBuilder(args);

// Configure CORS policy
// Configures Cross-Origin Resource Sharing so that your Angular frontend (running on http://localhost:4200) 
// is permitted to talk to this backend API without browser security blocks.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Registers Swagger services for OpenAPI documentation generation.

// Register WideWorldContext once with the connection string name and timeout
// Binds EF Core to SQL Server using the connection string from appsettings.json.
builder.Services.AddDbContext<WideWorldContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("WWIConString"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.CommandTimeout(300); // Extends SQL command timeout to 300 seconds for heavy WWI queries.
            sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery); // Configures split queries as the default behavior for related collection loading.
        }
    )
);

// Register Repository and Service layers (Dependency Injection)
// Scoped services use one instance per dependency injection scope, which normally corresponds to one HTTP request.
// Map each interface to its concrete implementation rather than registering the concrete class directly.
// This allows for easier unit testing and swapping implementations.

// Register repository implementations for data access.
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<ISalesRepository, SalesRepository>();

// Register service implementations for business operations.
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ISalesService, SalesService>();

builder.Services.AddMemoryCache(); // Registers ASP.NET Core memory cache services used by the customer service.

// Builds the web application using the registered services
// and application configuration.
var app = builder.Build();

// Warm up the database context on startup to reduce initial query overhead.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<WideWorldContext>();

    // Order by the primary key before limiting the result to ensure
    // deterministic selection and avoid EF Core's unordered query warning.
    // AsNoTracking avoids unnecessary change tracking for this read-only query.
    // The result is discarded because the query is only used for initialization.
    _ = dbContext.Customers
        .AsNoTracking()
        .OrderBy(c => c.CustomerId)
        .Take(1)
        .ToList();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Enables the interactive Swagger UI in the Development environment.
}

app.UseCors("AllowAngularDev"); // Activates the CORS policy defined above.

app.UseAuthorization();
app.MapControllers(); // Maps incoming HTTP routes to your controller endpoints.

app.Run(); // Starts the web application server.
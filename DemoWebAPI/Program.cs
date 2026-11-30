// Import the necessary namespaces for the application
using DemoWebAPI.Data;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using DemoWebAPI.Service;
using Microsoft.EntityFrameworkCore;

// Creates the web application builder used to configure services and the dependency injection container.
var builder = WebApplication.CreateBuilder(args);

// 1. Add CORS policy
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
builder.Services.AddSwaggerGen(); // Enables interactive API testing documentation

// Register WideWorldContext once with the connection string name and timeout
// Binds EF Core to SQL Server using the connection string from appsettings.json.
builder.Services.AddDbContext<WideWorldContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("WWIConString"),
        sqlServerOptionsAction: sqlOptions =>
        {
            sqlOptions.CommandTimeout(300); // Extends SQL command timeout to 300 seconds for heavy WWI queries.
            sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery); // Globally enforces split queries for heavy order includes.
        }
    )
);

// Register Repository and Service layers (Dependency Injection)
// Scoped lifetime means a new instance is created per HTTP request.
// Map the interface to its concrete implementation class instead of registering the concrete class directly.
// This allows for easier unit testing and swapping implementations.
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddMemoryCache(); // Registers ASP.NET Core memory cache services used by the customer service.

var app = builder.Build();

// Warm up the database context on startup to absorb the cold-start hit
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<WideWorldContext>();
    // Forces EF Core and SQL Server to compile and cache the execution plan early
    _ = dbContext.Customers.Take(1).ToList(); // _: Discards the result since we only want to warm up the context, not use the data.
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Automatically boots up the Swagger test page when running locally.
}

app.UseCors("AllowAngularDev"); // Activates the CORS policy defined above.

app.UseAuthorization();
app.MapControllers(); // Maps incoming HTTP routes to your controller endpoints.

app.Run(); // Starts the web application server.
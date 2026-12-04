# WWI-API – COMP268 Final Project

## About WWI-API

WWI-API is a RESTful Web API that works with the Wide World Importers (WWI) database. Our team is using Johnny's existing COMP267 backend application as a starting point and extending its functionality for our COMP268 final project.

The application is developed using ASP.NET Core, .NET 10, Entity Framework Core, and SQL Server. It follows a layered architecture that includes controllers, repositories, services, entity models, and Data Transfer Objects (DTOs).

For this project, we selected Scenario 3 – Sales Performance Tracker, based on Johnny's previous work in Labs 1 and 2. Since we worked on different scenarios during the previous labs, we agreed to use the Sales Performance Tracker as the basis for our final project.

Our current iteration focuses on monthly sales revenue reporting and calculating month-over-month (MoM) percentage changes across different sales territories.

## The Development Team

**Team Name:** JDDevelopers

| Team Member | Role |
|---|---|
| Dev Vinodkumar Pawar | Operations Specialist |
| Jiahui Liu (Johnny) | Developer |

As the Operations Specialist, Dev is responsible for maintaining project documentation, verifying the application configuration, developing independent SQL verification queries, preparing API test cases, and validating the results returned by the API.

As the Developer, Johnny is responsible for implementing entity models, configuring database mappings, creating DTOs, developing the repository and service layers, implementing revenue calculations, and developing the API endpoints.

Both team members are responsible for sprint planning, DTO design, troubleshooting, integration testing, code reviews, and the final sprint review. We will work together to resolve any issues encountered during development and testing.

## Project Vision

The following product vision was established by Johnny in Lab 1 for Scenario 3 – Sales Performance Tracker:

The Sales Performance Tracker provides sales representatives with a centralized dashboard for monitoring monthly sales, identifying valuable customer accounts, and comparing actual revenue against projected sales across different regions. By organizing transaction data into clear performance indicators, the system helps representatives recognize changes in purchasing patterns and areas requiring additional attention. The dashboard aims to support informed sales planning, strengthen customer relationships, and improve regional sales performance.

For our final project, we are focusing on the monthly regional sales reporting portion of this vision. We aim to provide accurate and maintainable API endpoints that support comparisons of monthly sales revenue across different territories within a selected reporting year.

## Current Features

### Existing Features

The following functionality is available from the existing COMP267 backend application:

* Connection to the WWI database using Entity Framework Core.
* Customer and order API endpoints.
* Entity models and database mappings.
* Repository and service layers.
* Data Transfer Objects (DTOs).
* Dependency injection.
* Swagger UI for API testing.

### Selected User Story

**User Story 1 – Analyzing Monthly Sales by Region**

As a sales representative, I want to compare monthly sales revenue across different regions, so that I can identify changes in customer purchasing activity and determine which markets require additional sales attention.

#### Acceptance Criteria

1. The dashboard displays total monthly sales revenue for each selected region using sales invoices within the selected reporting period.
2. The sales representative can select one or more geographical regions and a calendar year. The dashboard updates the monthly revenue totals for each selected region, allowing comparisons within the same reporting period.
3. For each month after the first month in the selected reporting period, the system calculates the percentage change in revenue as ((current month revenue − previous month revenue) ÷ previous month revenue) × 100. When the previous month's revenue is zero, the percentage change is displayed as “N/A” to avoid division by zero.

We are implementing the backend functionality required to support these acceptance criteria. The API responses will be demonstrated and tested using Swagger or Postman.

### Features Under Development

* Retrieve the available reporting years from the WWI database.
* Retrieve the available sales territories.
* Retrieve monthly sales revenue for a selected calendar year.
* Filter monthly revenue by one or more sales territories.
* Calculate MoM percentage changes independently for each territory.
* Handle partial reporting years based on available invoice data.
* Handle missing months and zero-revenue situations.
* Validate reporting years and sales territory selections.
* Return appropriate HTTP responses for successful and invalid requests.

### Revenue Calculation and Reporting Rules

We agreed on the following business rules during sprint planning:

* Revenue is calculated by summing invoice-line quantities multiplied by their unit prices, excluding tax.
* Revenue is grouped by calendar year, month, and sales territory.
* Sales territories are determined using each customer's current delivery city and its associated state or province.
* Months without transactions within the available reporting coverage return zero revenue.
* Months outside the available reporting coverage are excluded.
* Available reporting coverage is determined from the invoice dates in the database.
* MoM percentage changes are calculated independently for each sales territory.
* The first reporting month and months following zero revenue return null for the percentage change, representing N/A.
* Signed invoice-line amounts are preserved without additional credit-note adjustments.
* Missing unit prices are treated as data-quality issues rather than zero-value transactions.
* Percentage changes are rounded to two decimal places.

### Planned API Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/sales/territories` | Retrieve available sales territories |
| GET | `/api/sales/reporting-years` | Retrieve available reporting years |
| GET | `/api/sales/monthly-revenue` | Retrieve monthly revenue and MoM changes for a selected year and one or more territories |

An example monthly revenue request is:

`GET /api/sales/monthly-revenue?year=2015&territories=Far%20West&territories=Great%20Lakes`

The monthly revenue response will contain the reporting year, month, sales territory, total pre-tax revenue, and MoM percentage change.

## Branching Convention

Our team uses Git and GitHub to manage source code and keep track of project changes. Working on separate branches allows us to complete individual tasks without directly affecting the main branch.

We use the following branching convention:

| Branch | Purpose |
|---|---|
| `main` | Stable, integrated version of the application |
| `project-setup` | Initial project setup and documentation |
| `feature/*` | Development of new functionality |
| `fix/*` | Bug fixes and application corrections |
| `docs/*` | Documentation updates |

The `feature/monthly-revenue` branch is used to implement User Story 1.

Each team member is responsible for committing their changes with clear and meaningful commit messages. When a set of changes is ready for integration, we will create a pull request targeting the main branch.

We will review each other's changes, resolve any merge conflicts, and approve the pull requests before merging. After merging, both team members will synchronize their local repositories with the updated main branch.

## Setup and Running Instructions

### Requirements

Before running the application, make sure the following software and resources are available:

* .NET 10 SDK.
* SQL Server.
* A restored WideWorldImporters database.
* Git.
* Access to the shared GitHub repository.

We recommend using Visual Studio with .NET 10 support for development and SQL Server Management Studio (SSMS) for database investigation and SQL verification.

### How to Run the Project

1. Clone the shared GitHub repository:

   `git clone https://github.com/devpawar11676-hash/FinalProject-JDDevelopers.git`

2. Open the DemoWebAPI folder.

3. Open the DemoWebAPI.slnx solution in Visual Studio.

4. Restore the required NuGet packages.

5. Locate the WWIConString connection string under ConnectionStrings in appsettings.json.

6. Update the SQL Server instance name to match your local installation. The existing configuration uses Windows Authentication and connects to the WideWorldImporters database.

7. Make sure the SQL Server instance is running and the database is accessible.

8. Press Ctrl + Shift + B to build the solution.

9. Select the HTTP launch profile and run the application.

10. Open Swagger at http://localhost:5151/swagger to view and test the available API endpoints.

### Running from the Command Line

The application can also be built and started using the .NET CLI.

From the DemoWebAPI directory, run the following commands:

`dotnet restore`

`dotnet build`

`dotnet run --launch-profile http`

Once the application starts, open http://localhost:5151/swagger in a web browser.

Swagger is enabled when the application runs in the Development environment. The HTTP launch profile uses this environment by default.

### Database Configuration

Each team member should use a connection string that matches their local SQL Server configuration

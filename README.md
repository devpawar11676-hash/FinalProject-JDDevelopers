# WWI-API – COMP268 Final Project

## About WWI-API

WWI-API is a RESTful Web API that works with the Wide World Importers (WWI) database. Our team used Johnny's existing COMP267 backend application as a starting point and extended its functionality for our COMP268 final project.

The application is developed using ASP.NET Core, .NET 10, Entity Framework Core, and SQL Server. It follows a layered architecture that includes controllers, repositories, services, entity models, and Data Transfer Objects (DTOs).

For this project, we selected Scenario 3 – Sales Performance Tracker, based on Johnny's previous work in Labs 1 and 2. Since we worked on different scenarios during the previous labs, we agreed to use the Sales Performance Tracker as the basis for our final project.

Our completed iteration focuses on monthly sales revenue reporting and calculating month-over-month (MoM) percentage changes across different sales territories.

## The Development Team

**Team Name:** JDDevelopers

| Team Member | Role |
|---|---|
| Dev Vinodkumar Pawar | Operations Specialist |
| Jiahui Liu (Johnny) | Developer |

As the Operations Specialist, Dev was responsible for maintaining project documentation, verifying the application configuration, configuring the GitHub Actions workflow, and verifying continuous integration pipeline runs. He also developed independent SQL verification queries, prepared API test cases, performed acceptance and regression testing, and validated the results returned by the API.

As the Developer, Johnny was responsible for implementing entity models, configuring database mappings, creating DTOs, developing the repository and service layers, implementing revenue calculations, and developing the API endpoints.

Both team members worked together on sprint planning, DTO design, troubleshooting, integration testing, and code reviews. We collaborated throughout the sprint to resolve issues encountered during development and testing and prepare for the final sprint review.

## Project Vision

The following product vision was established by Johnny in Lab 1 for Scenario 3 – Sales Performance Tracker:

The Sales Performance Tracker provides sales representatives with a centralized dashboard for monitoring monthly sales, identifying valuable customer accounts, and comparing actual revenue against projected sales across different regions. By organizing transaction data into clear performance indicators, the system helps representatives recognize changes in purchasing patterns and areas requiring additional attention. The dashboard aims to support informed sales planning, strengthen customer relationships, and improve regional sales performance.

For our final project, we focused on the monthly regional sales reporting portion of this vision. We aim to provide accurate and maintainable API endpoints that support comparisons of monthly sales revenue across different territories within a selected reporting year.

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

We have implemented the backend functionality required to support these acceptance criteria and tested the API responses using Swagger. The scope of this project is to provide the API functionality required by the sales performance dashboard rather than develop a graphical dashboard interface.

### Implemented Features – COMP268

The following features were implemented during this iteration:

* Retrieve the available reporting years from the WWI database.
* Retrieve the available sales territories.
* Retrieve monthly sales revenue for a selected calendar year.
* Filter monthly revenue by one or more sales territories.
* Calculate MoM percentage changes independently for each territory.
* Handle partial reporting years based on available invoice data.
* Handle missing months and zero-revenue situations.
* Validate reporting years and sales territory selections.
* Return appropriate HTTP responses for successful and invalid requests.

#### Improvements to Existing Functionality

During the sprint, we also made two improvements to the existing COMP267 backend:

* Improved customer list retrieval by removing unnecessary nested order loading.
* Corrected customer detail retrieval to return the five most recent orders and their associated order lines.

These improvements were made to support the existing functionality and were verified during regression testing.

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

### Current API Endpoints

The application currently provides eight API endpoints across three resources: Customers, Orders, and Sales.

#### Customer Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/customers` | Retrieve customers |
| GET | `/api/customers/{id}` | Retrieve customer details and recent orders |
| POST | `/api/customers` | Create a customer |

#### Order Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/orders` | Retrieve orders, optionally filtered by customer |
| GET | `/api/orders/{id}` | Retrieve a specific order and its order lines |

#### Sales Endpoints – US1

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/sales/territories` | Retrieve available sales territories |
| GET | `/api/sales/reporting-years` | Retrieve available reporting years |
| GET | `/api/sales/monthly-revenue` | Retrieve monthly revenue and MoM changes for a selected year and one or more territories |

#### Monthly Revenue Query Parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| `year` | Integer | Yes | An available reporting year |
| `territories` | String array | Yes | One or more valid sales territories |

An example monthly revenue request is:

`GET /api/sales/monthly-revenue?year=2015&territories=Far%20West&territories=Great%20Lakes`

The monthly revenue response contains the reporting year, month, sales territory, total pre-tax revenue, and MoM percentage change.

## Branching Convention

Our team uses Git and GitHub to manage source code and keep track of project changes. Working on separate branches allowed us to complete individual tasks without directly affecting the main branch.

We used the following branching convention:

| Branch | Purpose |
|---|---|
| `main` | Stable, integrated version of the application |
| `chore/*` | Project setup, maintenance, and CI configuration |
| `feature/*` | Development of new functionality |
| `fix/*` | Bug fixes and application corrections |
| `docs/*` | Documentation updates |

### Project Branches

| Branch | Responsibility |
|---|---|
| `chore/project-setup` | Dev – Project setup and CI configuration |
| `feature/monthly-revenue` | Johnny – User Story 1 implementation |
| `docs/update-readme` | Dev – Final project documentation |

Each team member committed their changes using clear and meaningful commit messages. When changes were ready for integration, pull requests were created targeting the main branch.

We reviewed each other's changes, verified the application functionality, and checked the GitHub Actions results before approving and merging pull requests. After merging, we synchronized our local repositories with the updated main branch.

## GitHub Actions

We configured GitHub Actions to automate the continuous integration (CI) process for our project. The workflow helps us verify that the application builds successfully, follows the required code formatting standards, and can be published.

The workflow is named **JDDevelopers CI** and is located in `.github/workflows/ci.yml`.

### Workflow Configuration

| Configuration | Details |
|---|---|
| Workflow name | JDDevelopers CI |
| Runner | `ubuntu-latest` |
| SDK | .NET 10.0.x |
| Build configuration | Release |
| Push triggers | `main`, `feature/**`, `chore/**`, `fix/**`, `docs/**` |
| Pull request trigger | Pull requests targeting `main` |
| Manual trigger | `workflow_dispatch` |
| Publish directory | `./publish` |

### Continuous Integration Workflow

The workflow performs the following steps:

1. Checkout the repository to retrieve the source code.
2. Set up the .NET 10 SDK.
3. Restore the required NuGet dependencies.
4. Build the solution using the Release configuration.
5. Verify code formatting using `dotnet format`.
6. Publish the application to the specified output directory.

We successfully executed and verified the workflow during development and final integration. This helped us check that our changes were built and published successfully before merging them into the main branch.

The workflow focuses on dependency restoration, build verification, code formatting, and application publishing. Database acceptance testing and regression testing were performed separately in our local environments. The workflow does not automatically deploy the application or upload downloadable build artifacts.

The workflow runs and their results can be viewed on the [GitHub Actions dashboard](https://github.com/devpawar11676-hash/FinalProject-JDDevelopers/actions).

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

10. Open Swagger at http://localhost:5151/swagger/index.html to view and test the available API endpoints.

### Running from the Command Line

The application can also be built and started using the .NET CLI.

From the DemoWebAPI directory, run the following commands:

Restore the required dependencies:

`dotnet restore DemoWebAPI.slnx`

Build the solution:

`dotnet build DemoWebAPI.slnx --configuration Release --no-restore`

Run the application:

`dotnet run --project DemoWebAPI.csproj --configuration Release --no-build --launch-profile http`

Once the application starts, open http://localhost:5151/swagger/index.html in a web browser.

Swagger is enabled when the application runs in the Development environment. The HTTP launch profile uses this environment by default.

### Database Configuration

Each team member should use a connection string that matches their local SQL Server configuration.

During development and testing, we used the following configurations:

| Configuration | Details |
|---|---|
| Johnny's SQL Server instance | `localhost\SQLEXPRESS` |
| Dev's SQL Server instance | `localhost` |
| Database name | `WideWorldImporters` |
| Authentication | Windows Authentication |
| Connection string key | `WWIConString` |

Before running the application, make sure the SQL Server instance name in the connection string matches your local installation and that the WideWorldImporters database is accessible.

Machine-specific changes to the connection string should remain local and should not be committed to the shared GitHub repository.

## Testing and Verification

We performed several types of testing throughout the sprint to verify the new sales reporting functionality and ensure that the existing customer and order endpoints continued to work correctly.

| Testing Activity | Result |
|---|---|
| SQL verification | Six independent reference queries executed |
| US1 acceptance testing | 16 acceptance test cases reviewed |
| Revenue calculation verification | Matched available SQL reference results |
| Edge-case verification | Controlled testing and code inspection |
| Customer and order regression testing | Passed |
| Final integration smoke testing | 12 out of 12 tests passed across both environments |
| GitHub Actions | Successful integrated build and publish |

The independent acceptance testing covered available reporting years, sales territories, monthly revenue, multiple territory selections, partial reporting years, MoM percentage changes, and invalid input scenarios.

We compared the API responses against independent SQL query results to verify the accuracy of the revenue calculations. Edge cases involving missing months and zero previous-month revenue that could not be naturally reproduced using the existing dataset were reviewed through controlled testing or code inspection rather than being recorded as successful runtime API tests.

During development, we also investigated intermittent SQL Server performance issues. The memory contention issue was mitigated under the tested conditions.

Based on our acceptance testing, regression testing, and final integration results, the implemented backend functionality satisfies all three acceptance criteria for User Story 1.
# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

BlazeDapper is a .NET 7 Blazor Server application featuring a generic datatable component with sorting, paging, and filtering capabilities, paired with a dynamic SQL query builder using the Dapper ORM. The project prioritizes educational value and demonstrates generic programming with reflection over production-ready multi-stack patterns.

## Build and Run Commands

### Build the solution
```bash
dotnet build BlazeDapper.sln
```

### Run the application
```bash
dotnet run --project BlazeDapper.Web/BlazeDapper.Web.csproj
```

### Build specific projects
```bash
dotnet build BlazeDapper.COMPONENTS/BlazeDapper.COMPONENTS.csproj
dotnet build BlazeDapper.DAL/BlazeDapper.DAL.csproj
dotnet build BlazeDapper.MODELS/BlazeDapper.MODELS.csproj
```

### Clean and rebuild
```bash
dotnet clean BlazeDapper.sln
dotnet build BlazeDapper.sln
```

## Initial Setup

1. Run the database setup scripts located in `BlazeDapper.DAL/DBSetup/`:
   - `sample-model.sql` - Creates the database schema
   - `sample-data.sql` - Populates the database with sample Northwind data

2. Update the connection string in `BlazeDapper.Web/appsettings.json` under `ConnectionStrings:TheConnection`

3. Update `BlazeDapper.DAL/SQLConstants.cs` to match your database name (currently hardcoded to `[BlazeDapper]`)

## Architecture

### Project Structure

- **BlazeDapper.Web** - Blazor Server host project containing pages and startup configuration
- **BlazeDapper.COMPONENTS** - Razor class library with the generic datatable component and child components
- **BlazeDapper.MODELS** - Entity models, data transfer objects, and utility classes
- **BlazeDapper.DAL** - Data access layer using Dapper, including the QueryGenerator

### Key Architecture Patterns

**Generic Datatable Component Flow:**
The datatable system uses a generic base class pattern where pages inherit from `PagedDataSetBase<T>` (BlazeDapper.COMPONENTS/PagedDataSet/PagedDataSetBase.cs). This base handles:
- Paging (next/previous page)
- Sorting (column-based with ascending/descending toggle)
- Filtering (multi-column with type-aware filters)
- Link actions for navigation between related entities

**Dynamic Query Generation:**
`QueryGenerator.cs` (BlazeDapper.DAL/Utilities/) uses reflection to dynamically build SQL queries based on:
- Generic type `T` to extract column names from properties
- `PagedDataRequest` containing filter, paging, and sorting parameters
- Entity type mapping to determine source table (via switch statement in `GetSourceTable<T>()`)

The query generation produces parameterized queries with:
1. A COUNT query for total records
2. A filtered, sorted, and paged SELECT query

Both queries are executed via Dapper's `QueryMultipleAsync` in `QueryRunner.GetEntityCollection<T>()`.

**Attribute-Driven Display:**
Entity models use custom attributes to control UI behavior:
- `[Display("name")]` - Controls column header display text
- `[OrderColumn(Descending: bool)]` - Sets default sort column and direction
- `[LinkAction]` - Marks columns that should render as navigation links

The `FilterColumns.GetColumnHeadings<T>()` method uses reflection to extract these attributes and build the `QueryFilter` list for each column.

**Repository Pattern:**
`TheRepository` implements `ITheRepository` with specific methods for each entity type (GetCustomers, GetOrders, etc.). All methods delegate to the generic `QueryRunner.GetEntityCollection<T>()`, which handles the query generation and execution.

### Component Hierarchy

Pages (e.g., Customers.razor) inherit from `PagedDataSetBase<T>` and contain:
- `PagedDataTable<T>` component which renders:
  - `DataHeaderRow` containing multiple `DataHeaderItem` components (one per column)
    - Each `DataHeaderItem` contains a `DataHeaderItemFilter` for filtering
  - Multiple `DataItemRow` components (one per data row)
  - `Paging` component for page navigation

### Data Flow

1. Page initialization calls `OnInitializedAsync()` in `PagedDataSetBase<T>`
2. `FilterColumns.GetColumnHeadings<T>()` uses reflection to build column filters from entity properties
3. `PagedDataRequest` is created with filters and paging info
4. Page calls abstract `GetItems()` which must be implemented to call the repository
5. Repository delegates to `QueryRunner.GetEntityCollection<T>()`
6. `QueryGenerator.GetQuery<T>()` dynamically builds SQL from the request
7. `QueryGenerator.GetQueryParams()` builds parameterized values for safe SQL execution
8. Dapper executes the query and returns `PagedResultSet<List<T>>`
9. Component renders data with sorting/filtering/paging controls

### Important Implementation Notes

- **Table Mapping:** Adding new entities requires updating `GetSourceTable<T>()` in QueryGenerator.cs and `SQLConstants.cs` with the table name
- **Filter Types:** QueryGenerator supports String (LIKE), Int32/Decimal (equals), Boolean, and DateTime (before/after/between) filters
- **Navigation Logic:** The `HandleLinkAction()` method in PagedDataSetBase contains hardcoded navigation routes for entity relationships (should ideally be moved to page logic)
- **Multiple Search Terms:** String and numeric filters support multiple OR'd search terms via the `SearchTerms` list
- **Transaction Isolation:** All queries use `READ UNCOMMITTED` isolation level for performance

### Dependency Injection

Services registered in Program.cs:
- `TheDataContext` (Singleton) - Database connection factory
- `ITheRepository` → `TheRepository` (Singleton) - Data access

## Common Debugging Entry Points

- `BlazeDapper.COMPONENTS/PagedDataSet/PagedDataSetBase.cs:30` - OnInitializedAsync() - Start of data loading
- `BlazeDapper.DAL/Utilities/QueryGenerator.cs:9` - GetQuery() - SQL query generation entry point
- `BlazeDapper.DAL/Utilities/QueryRunner.cs:8` - GetEntityCollection() - Dapper query execution

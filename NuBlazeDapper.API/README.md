# NuBlazeDapper API

A .NET 9 Web API backend for the NuBlazeDapper application, providing RESTful endpoints for data access with built-in support for paging, filtering, and sorting.

## Overview

This API serves as the backend for a Vue 3 frontend, replacing the original Blazor Server architecture. It leverages the existing BlazeDapper DAL and MODELS projects to provide a clean separation between frontend and backend.

## Architecture

### Project Structure

```
NuBlazeDapper.API/
├── Controllers/              # API endpoints
│   ├── BaseEntityController.cs
│   ├── CustomersController.cs
│   ├── OrdersController.cs
│   ├── ProductsController.cs
│   ├── SuppliersController.cs
│   └── OrderItemsController.cs
├── DTOs/                     # Data Transfer Objects
│   ├── ColumnMetadataDto.cs
│   ├── PagedDataRequestDto.cs
│   └── PagedResultSetDto.cs
├── Services/                 # Business logic
│   ├── EntityMetadataService.cs
│   └── DtoMapper.cs
├── Program.cs
└── appsettings.json
```

### Dependencies

- **BlazeDapper.DAL** - Data access layer with Dapper-based query generation
- **BlazeDapper.MODELS** - Entity models and data structures
- **.NET 9** - Latest .NET framework
- **Swashbuckle** - Swagger/OpenAPI documentation

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server instance
- Existing BlazeDapper database (see BlazeDapper.DAL/DBSetup/)

### Configuration

1. **Update Connection String**

   Edit `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "TheConnection": "Data Source=YOUR_SERVER;Initial Catalog=YOUR_DATABASE;MultipleActiveResultSets=True;Integrated Security=true;TrustServerCertificate=true;"
     }
   }
   ```

2. **Update Database Name in SQLConstants**

   If your database name differs from "BlazeDapper", update `BlazeDapper.DAL/SQLConstants.cs`:
   ```csharp
   public const string CustomerTable = "[YourDatabaseName].[dbo].[Customer]";
   // ... update other table constants
   ```

### Build and Run

```bash
# Navigate to the API project
cd NuBlazeDapper/NuBlazeDapper.API

# Restore packages (using custom nuget.config to avoid Azure feed issues)
dotnet restore --configfile ../nuget.config

# Build the project
dotnet build

# Run the API
dotnet run
```

The API will start on:
- HTTPS: `https://localhost:7XXX` (port will vary)
- HTTP: `http://localhost:5XXX` (port will vary)

### Access Swagger UI

Once running, navigate to:
```
https://localhost:7XXX/swagger
```

## API Endpoints

All controllers follow the same pattern and provide two main endpoints:

### 1. Get Metadata

Retrieves column metadata for the entity, including display names, data types, and default sort configuration.

**Endpoint:** `GET /api/{controller}/metadata`

**Example:**
```http
GET /api/customers/metadata
```

**Response:**
```json
[
  {
    "columnName": "Id",
    "displayName": "Item Id",
    "columnType": "Int32",
    "hasLinkAction": false,
    "defaultOrderColumn": "Id",
    "defaultOrderDescending": false
  },
  {
    "columnName": "FirstName",
    "displayName": "First Name",
    "columnType": "String",
    "hasLinkAction": false,
    "defaultOrderColumn": "Id",
    "defaultOrderDescending": false
  }
  // ... more columns
]
```

### 2. Search with Paging/Filtering/Sorting

Searches entities with support for pagination, filtering, and sorting.

**Endpoint:** `POST /api/{controller}/search`

**Example:**
```http
POST /api/customers/search
Content-Type: application/json

{
  "paging": {
    "pageNumber": 1,
    "pageSize": 10,
    "orderColumn": "LastName",
    "orderDescending": false
  },
  "filterSet": [
    {
      "columnName": "City",
      "columnType": "String",
      "searchTerms": ["London"],
      "filterType": 1
    }
  ]
}
```

**Response:**
```json
{
  "startRecord": 1,
  "endRecord": 10,
  "totalRecords": 45,
  "currentPageNumber": 1,
  "pageSize": 10,
  "totalPages": 5,
  "hasNextPage": true,
  "hasPreviousPage": false,
  "data": [
    {
      "id": 1,
      "firstName": "John",
      "lastName": "Smith",
      "city": "London",
      "country": "UK",
      "phone": "555-1234"
    }
    // ... more records
  ]
}
```

## Available Controllers

| Controller | Endpoint | Entity |
|------------|----------|--------|
| CustomersController | `/api/customers` | Customer |
| OrdersController | `/api/orders` | Order |
| ProductsController | `/api/products` | Product |
| SuppliersController | `/api/suppliers` | Supplier |
| OrderItemsController | `/api/orderitems` | OrderItem |

## Request/Response Models

### PagedDataRequestDto

```typescript
{
  paging: {
    pageNumber: number       // Current page (1-based)
    pageSize: number         // Records per page
    orderColumn: string      // Column to sort by
    orderDescending: boolean // Sort direction
  },
  filterSet: [
    {
      columnName: string           // Column to filter
      columnType: string           // "String" | "Int32" | "DateTime" | "Boolean" | "Decimal"
      searchTerms: string[]        // Search values (multiple for OR)
      fromDate?: string           // For DateTime filters
      toDate?: string             // For DateTime filters
      filterType: FilterType      // 1=Contains, 2=Excludes, 3=Before, 4=After, 5=Between
      boolValue: BoolValue        // -1=Select, 1=True, 0=False
    }
  ]
}
```

### Filter Types

- **String filters**: Use `searchTerms` array (supports multiple values with OR logic)
- **Numeric filters**: Use `searchTerms` array for exact matches
- **DateTime filters**: Use `fromDate` and `toDate` with `filterType` (Before/After/Between)
- **Boolean filters**: Use `boolValue` (-1 for no filter, 1 for true, 0 for false)

### PagedResultSetDto

```typescript
{
  startRecord: number        // First record number on current page
  endRecord: number          // Last record number on current page
  totalRecords: number       // Total matching records
  currentPageNumber: number  // Current page number
  pageSize: number           // Records per page
  totalPages: number         // Total number of pages
  hasNextPage: boolean       // Can navigate to next page
  hasPreviousPage: boolean   // Can navigate to previous page
  data: T[]                  // Array of entity records
}
```

## CORS Configuration

The API is configured to accept requests from:
- `http://localhost:5173` (Vite default port)
- `http://localhost:3000` (Alternative dev server port)

To add additional origins, update `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("VueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000", "YOUR_ORIGIN_HERE")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
```

## Error Handling

All endpoints return appropriate HTTP status codes:

- `200 OK` - Successful request
- `400 Bad Request` - Invalid request payload
- `500 Internal Server Error` - Server-side error

Error responses include a JSON object:
```json
{
  "error": "Error description",
  "details": "Detailed error message"
}
```

## Query Generation

The API uses the existing `QueryGenerator` from BlazeDapper.DAL, which:
- Dynamically builds parameterized SQL queries based on entity type
- Supports complex filtering with type-aware operators
- Provides efficient paging with `OFFSET`/`FETCH`
- Uses `READ UNCOMMITTED` transaction isolation for performance

## Security Considerations

**Current Implementation:**
- No authentication/authorization
- Suitable for development/demo purposes only

**For Production:**
- Implement JWT authentication
- Add role-based authorization
- Validate all input parameters
- Implement rate limiting
- Use proper transaction isolation levels
- Update SQL Server package to address vulnerability (NU1903)

## Development Notes

### Known Warnings

- **NU1900**: Azure DevOps NuGet feeds are unreachable (ignorable, use `../nuget.config`)
- **NU1903**: Microsoft.Data.SqlClient 5.1.0 has a known vulnerability (inherited from BlazeDapper.DAL)

### Adding New Entities

To add a new entity:

1. Create the entity model in `BlazeDapper.MODELS`
2. Add repository method in `BlazeDapper.DAL/ITheRepository.cs` and `TheRepository.cs`
3. Update `QueryGenerator.GetSourceTable<T>()` with table mapping
4. Update `SQLConstants.cs` with table name
5. Create a new controller inheriting from `BaseEntityController<T>`

Example:
```csharp
[Route("api/[controller]")]
public class YourEntityController : BaseEntityController<YourEntity>
{
    public YourEntityController(ITheRepository repository, EntityMetadataService metadataService)
        : base(repository, metadataService)
    {
    }

    protected override async Task<PagedResultSet<List<YourEntity>>> GetEntityCollection(PagedDataRequest request)
    {
        return await Repository.GetYourEntities(request);
    }
}
```

## Next Steps

This API is designed to work with the Vue 3 frontend (to be implemented). The frontend will:
- Call `/metadata` on page load to build column definitions
- Call `/search` for data retrieval with user-defined filters/sorting/paging
- Use TypeScript types that mirror these DTOs
- Implement a generic datatable component for consistent UI

## Testing

Use Swagger UI to test endpoints interactively:

1. Start the API
2. Navigate to `/swagger`
3. Try the `/metadata` endpoint first to see available columns
4. Use the `/search` endpoint with various filter combinations

Example test scenarios:
- Empty filter set (returns all records, paginated)
- String filter with multiple search terms
- Date range filter
- Combined filters (AND logic)
- Different sort columns and directions

## License

This project follows the same license as the parent BlazeDapper repository.

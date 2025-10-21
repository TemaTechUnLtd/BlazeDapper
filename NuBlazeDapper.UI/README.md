# NuBlazeDapper.UI

A modern Vue 3 + TypeScript frontend for the NuBlazeDapper API, featuring a dynamic datatable with sorting, paging, and filtering.

## Tech Stack

- **Vue 3** - Progressive JavaScript framework with Composition API
- **TypeScript** - Type-safe development
- **Vite** - Fast development server and build tool
- **Axios** - HTTP client for API communication

## Project Structure

```
NuBlazeDapper.UI/
├── src/
│   ├── components/
│   │   └── DataTable/
│   │       └── DataTable.vue         # Generic datatable component
│   ├── composables/
│   │   └── usePagedData.ts           # Composable for paged data management
│   ├── services/
│   │   ├── api.config.ts             # Axios configuration
│   │   └── entity.service.ts         # Generic entity service
│   ├── types/
│   │   ├── api.types.ts              # API DTOs
│   │   └── entities.ts               # Entity models
│   ├── views/
│   │   └── CustomersView.vue         # Customers page
│   ├── App.vue                       # Main app component
│   └── main.ts                       # App entry point
├── .env                              # Environment variables
├── package.json
└── vite.config.ts
```

## Prerequisites

- Node.js 16+ and npm
- NuBlazeDapper.API running (see [../NuBlazeDapper.API/README.md](../NuBlazeDapper.API/README.md))

## Setup

1. **Install dependencies**
   ```bash
   npm install
   ```

2. **Configure API URL**

   Update `.env` with your API URL:
   ```
   VITE_API_URL=https://localhost:7000
   ```

   The port number should match where your NuBlazeDapper.API is running.

3. **Start development server**
   ```bash
   npm run dev
   ```

   The app will be available at `http://localhost:5173`

## Features

### DataTable Component

A reusable, generic datatable component that provides:

- **Sorting** - Click column headers to sort ascending/descending
- **Paging** - Navigate through large datasets with configurable page sizes
- **Filtering** - (Coming soon) Filter by column values
- **Metadata-driven** - Automatically builds columns from API metadata
- **Responsive** - Clean, modern UI that works on all screen sizes

### usePagedData Composable

A Vue composable that manages:

- Column metadata loading from API
- Data fetching with paging/sorting/filtering
- Pagination state (current page, total pages, etc.)
- Sort state (column, direction)
- Filter state (active filters)
- Loading and error states

### Entity Services

Generic service layer for API communication:

- `customersService` - Customer entity operations
- `ordersService` - Order entity operations
- `productsService` - Product entity operations
- `suppliersService` - Supplier entity operations
- `orderItemsService` - OrderItem entity operations

Each service provides:
- `getMetadata()` - Fetch column metadata
- `search(request)` - Search with paging/filtering/sorting

## Architecture

### Composition API Pattern

The app uses Vue 3's Composition API with the following pattern:

1. **Service Layer** (`services/`) - Handles API communication
2. **Composables** (`composables/`) - Reusable logic with reactive state
3. **Components** (`components/`) - Presentation components
4. **Views** (`views/`) - Page-level components that tie it all together

### Data Flow

```
View Component (CustomersView)
    ↓
usePagedData Composable
    ↓
Entity Service (customersService)
    ↓
Axios API Client
    ↓
NuBlazeDapper.API
```

### Type Safety

All API DTOs and entity models are strongly typed using TypeScript interfaces that match the C# backend models.

## Development

### Running the App

1. Start the API backend:
   ```bash
   cd ../NuBlazeDapper.API
   dotnet run
   ```

2. Start the Vue frontend:
   ```bash
   npm run dev
   ```

3. Open `http://localhost:5173` in your browser

### Building for Production

```bash
npm run build
```

The optimized production build will be in the `dist/` folder.

### Type Checking

```bash
npm run type-check
```

### Linting

```bash
npm run lint
```

## Usage Example

### Using the DataTable Component

```vue
<template>
  <DataTable
    :metadata="metadata"
    :data="data"
    :loading="loading"
    :error="error"
    :current-page="currentPage"
    :page-size="pageSize"
    :total-records="totalRecords"
    :total-pages="totalPages"
    :has-next-page="hasNextPage"
    :has-previous-page="hasPreviousPage"
    :start-record="startRecord"
    :end-record="endRecord"
    :order-column="orderColumn"
    :order-descending="orderDescending"
    @sort="sortBy"
    @next-page="nextPage"
    @previous-page="previousPage"
    @page-size-change="changePageSize"
  />
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import DataTable from '../components/DataTable/DataTable.vue'
import { usePagedData } from '../composables/usePagedData'
import { customersService } from '../services/entity.service'
import type { Customer } from '../types/entities'

const {
  metadata,
  data,
  loading,
  error,
  currentPage,
  pageSize,
  totalRecords,
  totalPages,
  hasNextPage,
  hasPreviousPage,
  startRecord,
  endRecord,
  orderColumn,
  orderDescending,
  initialize,
  nextPage,
  previousPage,
  changePageSize,
  sortBy
} = usePagedData<Customer>(customersService)

onMounted(() => {
  initialize()
})
</script>
```

## Next Steps

Planned features:

- [ ] Filtering UI components
- [ ] Multiple views (Orders, Products, Suppliers, OrderItems)
- [ ] Vue Router for navigation
- [ ] Search functionality
- [ ] Export to CSV/Excel
- [ ] Advanced filtering (date ranges, multi-select)
- [ ] Responsive mobile layout
- [ ] Dark mode
- [ ] Unit tests with Vitest
- [ ] E2E tests with Playwright

## Troubleshooting

### CORS Errors

If you see CORS errors in the browser console, ensure:

1. The API is running and accessible
2. The API's CORS policy includes your frontend URL (`http://localhost:5173`)
3. Check `NuBlazeDapper.API/Program.cs` for the CORS configuration

### API Connection Errors

If the API isn't responding:

1. Verify the API is running (`dotnet run` in NuBlazeDapper.API folder)
2. Check the API URL in `.env` matches the actual API port
3. Check the browser network tab for the actual error response

### Type Errors

If you get TypeScript errors:

1. Run `npm run type-check` to see detailed error messages
2. Ensure all types in `types/` match the backend DTOs
3. Check that imported types are correct

## License

This project follows the same license as the parent BlazeDapper repository.

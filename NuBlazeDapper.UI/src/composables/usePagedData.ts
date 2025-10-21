import { ref, computed, type Ref } from 'vue'
import type { EntityService } from '../services/entity.service'
import type {
  ColumnMetadata,
  PagedDataRequest,
  PagedResultSet,
  QueryFilter,
  PagingRequest
} from '../types/api.types'
import { FilterType, BoolValue } from '../types/api.types'

/**
 * Composable for managing paged data with filtering and sorting
 * @param service - Entity service instance for API communication
 */
export function usePagedData<T>(service: EntityService<T>) {
  // State
  const metadata = ref<ColumnMetadata[]>([]) as Ref<ColumnMetadata[]>
  const data = ref<T[]>([]) as Ref<T[]>
  const loading = ref(false)
  const error = ref<string | null>(null)

  // Pagination state
  const currentPage = ref(1)
  const pageSize = ref(10)
  const totalRecords = ref(0)
  const totalPages = ref(0)

  // Sort state
  const orderColumn = ref('')
  const orderDescending = ref(false)

  // Filter state
  const filters = ref<QueryFilter[]>([]) as Ref<QueryFilter[]>

  // Computed properties
  const hasNextPage = computed(() => currentPage.value < totalPages.value)
  const hasPreviousPage = computed(() => currentPage.value > 1)
  const startRecord = computed(() => {
    if (totalRecords.value === 0) return 0
    return (currentPage.value - 1) * pageSize.value + 1
  })
  const endRecord = computed(() => {
    const end = currentPage.value * pageSize.value
    return end > totalRecords.value ? totalRecords.value : end
  })

  /**
   * Load column metadata from the API
   */
  async function loadMetadata() {
    try {
      loading.value = true
      error.value = null
      const meta = await service.getMetadata()
      metadata.value = meta

      // Set default sorting from metadata
      const defaultColumn = meta.find(m => m.defaultOrderColumn)
      if (defaultColumn) {
        orderColumn.value = defaultColumn.defaultOrderColumn || ''
        orderDescending.value = defaultColumn.defaultOrderDescending
      }
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Failed to load metadata'
      console.error('Error loading metadata:', err)
    } finally {
      loading.value = false
    }
  }

  /**
   * Search for data with current filters, sorting, and paging
   */
  async function search() {
    try {
      loading.value = true
      error.value = null

      const request: PagedDataRequest = {
        paging: {
          pageNumber: currentPage.value,
          pageSize: pageSize.value,
          orderColumn: orderColumn.value,
          orderDescending: orderDescending.value
        },
        filterSet: filters.value
      }

      const result = await service.search(request)

      data.value = result.data
      totalRecords.value = result.totalRecords
      totalPages.value = result.totalPages
      currentPage.value = result.currentPageNumber
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Failed to search data'
      console.error('Error searching data:', err)
      data.value = []
    } finally {
      loading.value = false
    }
  }

  /**
   * Navigate to a specific page
   */
  function goToPage(page: number) {
    if (page < 1 || page > totalPages.value) return
    currentPage.value = page
    search()
  }

  /**
   * Navigate to next page
   */
  function nextPage() {
    if (hasNextPage.value) {
      goToPage(currentPage.value + 1)
    }
  }

  /**
   * Navigate to previous page
   */
  function previousPage() {
    if (hasPreviousPage.value) {
      goToPage(currentPage.value - 1)
    }
  }

  /**
   * Change page size and reset to first page
   */
  function changePageSize(newSize: number) {
    pageSize.value = newSize
    currentPage.value = 1
    search()
  }

  /**
   * Sort by a specific column
   */
  function sortBy(columnName: string) {
    if (orderColumn.value === columnName) {
      // Toggle sort direction if same column
      orderDescending.value = !orderDescending.value
    } else {
      // New column, default to ascending
      orderColumn.value = columnName
      orderDescending.value = false
    }
    currentPage.value = 1
    search()
  }

  /**
   * Add or update a filter
   */
  function addFilter(filter: QueryFilter) {
    const existingIndex = filters.value.findIndex(f => f.columnName === filter.columnName)
    if (existingIndex >= 0) {
      filters.value[existingIndex] = filter
    } else {
      filters.value.push(filter)
    }
    currentPage.value = 1
    search()
  }

  /**
   * Remove a filter by column name
   */
  function removeFilter(columnName: string) {
    filters.value = filters.value.filter(f => f.columnName !== columnName)
    currentPage.value = 1
    search()
  }

  /**
   * Clear all filters
   */
  function clearFilters() {
    filters.value = []
    currentPage.value = 1
    search()
  }

  /**
   * Initialize the composable (load metadata and initial data)
   */
  async function initialize() {
    await loadMetadata()
    await search()
  }

  return {
    // State
    metadata,
    data,
    loading,
    error,
    currentPage,
    pageSize,
    totalRecords,
    totalPages,
    orderColumn,
    orderDescending,
    filters,

    // Computed
    hasNextPage,
    hasPreviousPage,
    startRecord,
    endRecord,

    // Methods
    initialize,
    loadMetadata,
    search,
    goToPage,
    nextPage,
    previousPage,
    changePageSize,
    sortBy,
    addFilter,
    removeFilter,
    clearFilters
  }
}

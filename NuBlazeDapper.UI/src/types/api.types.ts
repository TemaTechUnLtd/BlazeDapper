// Enums matching C# backend
export enum FilterType {
  Contains = 1,
  Excludes = 2,
  Before = 3,
  After = 4,
  Between = 5
}

export enum BoolValue {
  Select = -1,
  False = 0,
  True = 1
}

// Column Metadata
export interface ColumnMetadata {
  columnName: string
  displayName: string
  columnType: string
  hasLinkAction: boolean
  defaultOrderColumn: string | null
  defaultOrderDescending: boolean
}

// Paging Request
export interface PagingRequest {
  pageNumber: number
  pageSize: number
  orderColumn: string
  orderDescending: boolean
}

// Query Filter
export interface QueryFilter {
  displayName: string
  columnName: string
  columnType: string
  searchTerms: string[]
  fromDate?: string | null
  toDate?: string | null
  filterType: FilterType
  hasLinkAction: boolean
  boolValue: BoolValue
}

// Paged Data Request
export interface PagedDataRequest {
  paging: PagingRequest
  filterSet: QueryFilter[]
}

// Paged Result Set
export interface PagedResultSet<T> {
  startRecord: number
  endRecord: number
  totalRecords: number
  currentPageNumber: number
  pageSize: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
  data: T[]
}

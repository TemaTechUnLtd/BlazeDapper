<template>
  <div class="data-table">
    <!-- Loading state -->
    <div v-if="loading" class="loading">
      Loading...
    </div>

    <!-- Error state -->
    <div v-if="error" class="error">
      {{ error }}
    </div>

    <!-- Table -->
    <div v-if="!loading && !error" class="table-container">
      <table class="table">
        <thead>
          <tr>
            <th
              v-for="column in metadata"
              :key="column.columnName"
              @click="onSort(column.columnName)"
              class="sortable"
            >
              {{ column.displayName }}
              <span class="sort-indicator">
                <template v-if="orderColumn === column.columnName">
                  {{ orderDescending ? '▼' : '▲' }}
                </template>
              </span>
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(row, index) in data" :key="index">
            <td v-for="column in metadata" :key="column.columnName">
              {{ getPropertyValue(row, column.columnName) }}
            </td>
          </tr>
          <tr v-if="data.length === 0">
            <td :colspan="metadata.length" class="no-data">
              No data available
            </td>
          </tr>
        </tbody>
      </table>

      <!-- Pagination -->
      <div class="pagination">
        <div class="pagination-info">
          Showing {{ startRecord }} to {{ endRecord }} of {{ totalRecords }} records
        </div>
        <div class="pagination-controls">
          <button
            @click="onPreviousPage"
            :disabled="!hasPreviousPage"
            class="btn"
          >
            Previous
          </button>
          <span class="page-info">
            Page {{ currentPage }} of {{ totalPages }}
          </span>
          <button
            @click="onNextPage"
            :disabled="!hasNextPage"
            class="btn"
          >
            Next
          </button>
        </div>
        <div class="page-size">
          <label for="pageSize">Page size:</label>
          <select
            id="pageSize"
            :value="pageSize"
            @change="onPageSizeChange"
          >
            <option value="10">10</option>
            <option value="25">25</option>
            <option value="50">50</option>
            <option value="100">100</option>
          </select>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { ColumnMetadata } from '../../types/api.types'

interface Props {
  metadata: ColumnMetadata[]
  data: any[]
  loading: boolean
  error: string | null
  currentPage: number
  pageSize: number
  totalRecords: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
  startRecord: number
  endRecord: number
  orderColumn: string
  orderDescending: boolean
}

interface Emits {
  (e: 'sort', columnName: string): void
  (e: 'nextPage'): void
  (e: 'previousPage'): void
  (e: 'pageSizeChange', size: number): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

function getPropertyValue(obj: any, propertyName: string): any {
  // Handle nested properties if needed
  return obj[propertyName] ?? ''
}

function onSort(columnName: string) {
  emit('sort', columnName)
}

function onNextPage() {
  emit('nextPage')
}

function onPreviousPage() {
  emit('previousPage')
}

function onPageSizeChange(event: Event) {
  const target = event.target as HTMLSelectElement
  emit('pageSizeChange', parseInt(target.value))
}
</script>

<style scoped>
.data-table {
  width: 100%;
  margin: 20px 0;
}

.loading,
.error {
  padding: 20px;
  text-align: center;
  font-size: 16px;
}

.error {
  color: #d32f2f;
  background-color: #ffebee;
  border: 1px solid #ef5350;
  border-radius: 4px;
}

.table-container {
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  overflow: hidden;
}

.table {
  width: 100%;
  border-collapse: collapse;
}

.table thead {
  background-color: #f5f5f5;
  border-bottom: 2px solid #e0e0e0;
}

.table th {
  padding: 12px 16px;
  text-align: left;
  font-weight: 600;
  color: #424242;
  cursor: pointer;
  user-select: none;
  white-space: nowrap;
}

.table th:hover {
  background-color: #eeeeee;
}

.sort-indicator {
  display: inline-block;
  margin-left: 8px;
  color: #1976d2;
  font-size: 12px;
}

.table tbody tr {
  border-bottom: 1px solid #e0e0e0;
}

.table tbody tr:hover {
  background-color: #f5f5f5;
}

.table td {
  padding: 12px 16px;
  color: #616161;
}

.no-data {
  text-align: center;
  padding: 40px 16px;
  color: #9e9e9e;
  font-style: italic;
}

.pagination {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px;
  background-color: #fafafa;
  border-top: 1px solid #e0e0e0;
  flex-wrap: wrap;
  gap: 16px;
}

.pagination-info {
  color: #616161;
  font-size: 14px;
}

.pagination-controls {
  display: flex;
  align-items: center;
  gap: 12px;
}

.page-info {
  color: #616161;
  font-size: 14px;
  min-width: 120px;
  text-align: center;
}

.btn {
  padding: 8px 16px;
  background-color: #1976d2;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  transition: background-color 0.2s;
}

.btn:hover:not(:disabled) {
  background-color: #1565c0;
}

.btn:disabled {
  background-color: #e0e0e0;
  color: #9e9e9e;
  cursor: not-allowed;
}

.page-size {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #616161;
  font-size: 14px;
}

.page-size select {
  padding: 6px 12px;
  border: 1px solid #e0e0e0;
  border-radius: 4px;
  background-color: white;
  cursor: pointer;
  font-size: 14px;
}

.page-size select:focus {
  outline: none;
  border-color: #1976d2;
}
</style>

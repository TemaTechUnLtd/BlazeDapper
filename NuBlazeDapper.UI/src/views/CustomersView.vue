<template>
  <div class="customers-view">
    <h1>Customers</h1>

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
  </div>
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

<style scoped>
.customers-view {
  padding: 20px;
  max-width: 1400px;
  margin: 0 auto;
}

h1 {
  color: #333;
  margin-bottom: 20px;
  font-size: 28px;
  font-weight: 600;
}
</style>

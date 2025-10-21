import { apiClient } from './api.config'
import type { ColumnMetadata, PagedDataRequest, PagedResultSet } from '../types/api.types'

/**
 * Generic entity service for API communication
 * Provides metadata retrieval and search functionality for any entity type
 */
export class EntityService<T> {
  private endpoint: string

  constructor(endpoint: string) {
    this.endpoint = endpoint
  }

  /**
   * Get column metadata for the entity
   * @returns Array of column metadata
   */
  async getMetadata(): Promise<ColumnMetadata[]> {
    const response = await apiClient.get<ColumnMetadata[]>(`/${this.endpoint}/metadata`)
    return response.data
  }

  /**
   * Search entities with paging, filtering, and sorting
   * @param request Paged data request with filters
   * @returns Paged result set with entities
   */
  async search(request: PagedDataRequest): Promise<PagedResultSet<T>> {
    const response = await apiClient.post<PagedResultSet<T>>(`/${this.endpoint}/search`, request)
    return response.data
  }
}

// Export singleton instances for each entity type
export const customersService = new EntityService('customers')
export const ordersService = new EntityService('orders')
export const productsService = new EntityService('products')
export const suppliersService = new EntityService('suppliers')
export const orderItemsService = new EntityService('orderitems')

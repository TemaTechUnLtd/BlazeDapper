// Entity types matching C# models

export interface Customer {
  id: number
  firstName: string
  lastName: string
  city: string
  country: string
  phone: string
}

export interface Order {
  id: number
  orderDate: string
  orderNumber: string
  customerId: number
  totalAmount: number
}

export interface Product {
  id: number
  productName: string
  supplierId: number
  unitPrice: number
  package: string
  isDiscontinued: boolean
}

export interface Supplier {
  id: number
  companyName: string
  contactName: string
  contactTitle: string
  city: string
  country: string
  phone: string
  fax: string
}

export interface OrderItem {
  id: number
  orderId: number
  productId: number
  unitPrice: number
  quantity: number
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  userId: number;
  name: string;
  email: string;
  role: string;
}

export interface User {
  id: number;
  name: string;
  email: string;
  role: 'Admin' | 'Sales' | 'Operations';
}

export interface Customer {
  id: number;
  name: string;
  mobile: string;
  city: string;
  registeredAt: string;
}

export interface CreateCustomerDto {
  name: string;
  mobile: string;
  city: string;
}

export interface Order {
  id: number;
  orderNumber: string;
  customerId: number;
  customerName: string;
  nationality: string;
  occupation: string;
  createdAt: string;
  assignedUserId: number;
  assignedUserName: string;
  foreignOfficeId?: number;
  foreignOfficeName: string;
  status: OrderStatus;
  statusText: string;
  notes: string;
}

export interface CreateOrderDto {
  customerId: number;
  nationality: string;
  occupation: string;
  assignedUserId: number;
  foreignOfficeId?: number;
  notes?: string;
}

export interface UpdateOrderStatusDto {
  newStatus: OrderStatus;
}

export interface OrderStatusLog {
  id: number;
  orderId: number;
  oldStatus: OrderStatus;
  oldStatusText: string;
  newStatus: OrderStatus;
  newStatusText: string;
  changedByUserId: number;
  changedByUserName: string;
  changedAt: string;
}

export const OrderStatus = {
  New: 1,
  Contracted: 2,
  CVSelected: 3,
  ForeignOffice: 4,
  Processing: 5,
  FlightBooked: 6,
  Arrived: 7,
  Completed: 8,
} as const;

export type OrderStatus = typeof OrderStatus[keyof typeof OrderStatus];

export interface DashboardStats {
  totalOrders: number;
  newOrders: number;
  processingOrders: number;
  arrivedOrders: number;
  ordersByNationality: Record<string, number>;
  ordersByOffice: Record<string, number>;
}

export interface ForeignOfficeOrder {
  id: number;
  orderNumber: string;
  customerName: string;
  nationality: string;
  occupation: string;
  status: number;
  statusText: string;
  createdAt: string;
}

export interface ForeignOffice {
  id: number;
  name: string;
  country: string;
  contactInfo: string;
  ordersCount: number;
  orders: ForeignOfficeOrder[];
}

export interface CreateForeignOfficeDto {
  name: string;
  country: string;
  contactInfo?: string;
}

export interface UpdateForeignOfficeDto {
  name?: string;
  country?: string;
  contactInfo?: string;
}

export interface ApiError {
  message: string;
  error?: string;
}

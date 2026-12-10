import { apiClient } from './client';
import type { Customer, CreateCustomerDto, Order } from '../types';

export const customersApi = {
  getAll: async (search?: string): Promise<Customer[]> => {
    const params = search ? { search } : {};
    const response = await apiClient.get<Customer[]>('/customers', { params });
    return response.data;
  },

  getById: async (id: number): Promise<Customer> => {
    const response = await apiClient.get<Customer>(`/customers/${id}`);
    return response.data;
  },

  getOrders: async (id: number): Promise<Order[]> => {
    const response = await apiClient.get<Order[]>(`/customers/${id}/orders`);
    return response.data;
  },

  create: async (customer: CreateCustomerDto): Promise<Customer> => {
    const response = await apiClient.post<Customer>('/customers', customer);
    return response.data;
  },

  update: async (id: number, customer: CreateCustomerDto): Promise<Customer> => {
    const response = await apiClient.put<Customer>(`/customers/${id}`, customer);
    return response.data;
  },
};

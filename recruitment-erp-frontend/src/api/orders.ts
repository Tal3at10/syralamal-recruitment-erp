import { apiClient } from './client';
import type { Order, CreateOrderDto, UpdateOrderStatusDto, OrderStatusLog } from '../types';

export const ordersApi = {
  getAll: async (): Promise<Order[]> => {
    const response = await apiClient.get<Order[]>('/orders');
    return response.data;
  },

  getById: async (id: number): Promise<Order> => {
    const response = await apiClient.get<Order>(`/orders/${id}`);
    return response.data;
  },

  getLogs: async (id: number): Promise<OrderStatusLog[]> => {
    const response = await apiClient.get<OrderStatusLog[]>(`/orders/${id}/logs`);
    return response.data;
  },

  create: async (order: CreateOrderDto): Promise<Order> => {
    const response = await apiClient.post<Order>('/orders', order);
    return response.data;
  },

  updateStatus: async (id: number, dto: UpdateOrderStatusDto): Promise<Order> => {
    const response = await apiClient.put<Order>(`/orders/${id}/status`, dto);
    return response.data;
  },

  reassign: async (id: number, newUserId: number): Promise<void> => {
    await apiClient.put(`/orders/${id}/assign`, newUserId);
  },
};
